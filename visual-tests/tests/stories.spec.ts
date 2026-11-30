import { expect, test, type Page } from '@playwright/test';
import { baselineName, captureTag, captureTitle, capturesFor, type Capture } from '../support/captures';
import { freezeAnimatedImages, freezeMedia } from '../support/freeze';
import { stories } from '../support/stories';

// Every story, or just the ones named in BEERCSS_STORY (comma separated ids) while iterating.
const only = (process.env.BEERCSS_STORY ?? '')
  .split(',')
  .map((id) => id.trim())
  .filter(Boolean);

const selected = only.length > 0 ? stories.filter((story) => only.includes(story.id)) : stories;

if (only.length > 0 && selected.length === 0) {
  throw new Error(`BEERCSS_STORY matched no story: ${only.join(', ')}.`);
}

/**
 * The catalog is generated from the app, so a story added, renamed or deleted without regenerating it
 * would be captured under an id the canvas no longer resolves, or not captured at all. This is what
 * keeps the committed `stories.json` honest, the way the orphan-baseline check keeps the PNGs honest.
 */
test('the story catalog matches the app', async ({ page }) => {
  await page.goto('/', { waitUntil: 'load', timeout: 60_000 });
  await page.waitForFunction(() => typeof window.BlazingStory !== 'undefined', null, {
    timeout: 60_000,
  });

  const index = await page.evaluate(() => window.BlazingStory!.getStoryIndex());

  const fromApp = Object.fromEntries(
    Object.values(index.entries)
      .filter((entry) => entry.type === 'story')
      .map((entry) => [entry.id, `${entry.title} -- ${entry.name}`]),
  );
  const fromCatalog = Object.fromEntries(
    stories.map((story) => [story.id, `${story.kind} -- ${story.name}`]),
  );

  expect(
    fromCatalog,
    "stories.json no longer matches the stories the app contains: run 'npm run stories' and commit the result",
  ).toEqual(fromApp);
});

/**
 * Blazor replaces a component that throws with its error banner, and the layout's <Beer> root
 * survives, so the guard above would not notice: the capture would quietly become a picture of the
 * error. Two select baselines were exactly that before those stories stopped passing a null model
 * to EditForm.
 */
async function failOnErrorBanner(page: Page, storyId: string): Promise<void> {
  const banner = page.locator('#blazor-error-ui');
  if (!(await banner.isVisible())) return;

  const shown = ((await banner.textContent()) ?? '').replace(/\s+/g, ' ').trim();
  throw new Error(
    `Story '${storyId}' rendered Blazor's error banner instead of the story: '${shown}'`,
  );
}

/** Opens a story's canvas and settles everything a capture depends on, leaving only the screenshot. */
async function openStory(page: Page, storyId: string, capture: Capture): Promise<void> {
  // The canvas reads `theme` back out of its own URL and hands it to <Beer>; a light capture keeps the
  // URL it always had, so nothing about the existing baselines depends on this parameter.
  const theme = capture.mode === 'dark' ? '&theme=dark' : '';

  await page.goto(`/iframe.html?id=${encodeURIComponent(storyId)}&viewMode=story${theme}`, {
    waitUntil: 'load',
    timeout: 60_000,
  });

  await page.waitForFunction(
    () => (document.querySelector('#app')?.childElementCount ?? 0) > 0,
    null,
    { timeout: 60_000 },
  );

  // Every story renders inside the layout's <Beer> root. Its absence means the id resolved to
  // nothing (BlazingStory shows "Couldn't find story matching..."), which is a catalog bug.
  try {
    await page.waitForFunction(() => Boolean(document.querySelector('.beer')), null, {
      timeout: 30_000,
    });
  } catch {
    const shown = ((await page.textContent('body')) ?? '').trim().slice(0, 200);
    throw new Error(
      `Story '${storyId}' did not render on its canvas. The canvas showed: '${shown}'`,
    );
  }

  await page.waitForLoadState('networkidle', { timeout: 60_000 });

  // A story may embed another page (the modules demo) that fetches and injects its own styles.
  for (const frame of page.frames().filter((frame) => frame !== page.mainFrame())) {
    await frame.waitForLoadState('networkidle', { timeout: 60_000 });
  }

  // The app only waits for fonts and stylesheets on its manager page, not on a canvas, so the fonts
  // still have to be awaited here.
  await page.evaluate(() => document.fonts.ready);

  // Blazing Story's own readiness signal: it resolves once the canvas has rendered and the opening
  // backdrop transition has finished, so nothing here reads the app's internal ready class or its
  // backdrop element.
  await page.waitForFunction(() => typeof window.BlazingStory !== 'undefined', null, {
    timeout: 30_000,
  });
  await page.evaluate(() => window.BlazingStory!.readyView());

  // The WebAssembly app finishes its first render after load; give the final layout a beat to settle.
  await page.waitForTimeout(150);

  await page.evaluate(freezeMedia);
  await page.evaluate(freezeAnimatedImages);

  // Last thing before the capture: a crashed render must fail the story, never become a baseline.
  await failOnErrorBanner(page, storyId);
}

for (const story of selected) {
  for (const capture of capturesFor(story)) {
    test(captureTitle(story, capture), { tag: captureTag(capture) }, async ({ page }) => {
      // The viewport belongs to the profile, so it is set before the first render rather than after.
      await page.setViewportSize(capture.viewport);
      await openStory(page, story.id, capture);

      // Playwright retries the screenshot until two consecutive captures match, so a frame taken
      // mid-render can never become a baseline.
      await expect(page).toHaveScreenshot(baselineName(story, capture), {
        fullPage: capture.fullPage,
      });
    });
  }
}
