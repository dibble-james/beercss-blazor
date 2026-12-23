import { expect, test, type Page } from '@playwright/test';
import { baselineName, captureTag, captureTitle, capturesFor, type Capture } from '../support/captures';
import { chooseFiles } from '../support/files';
import { freezeAnimatedImages, freezeMedia } from '../support/freeze';
import { stories, type Story } from '../support/stories';

// Every story, or just the ones named in BEERCSS_STORY (comma separated ids) while iterating.
const only = (process.env.BEERCSS_STORY ?? '')
  .split(',')
  .map((id) => id.trim())
  .filter(Boolean);

const selected = (only.length > 0 ? stories.filter((story) => only.includes(story.id)) : stories).filter((story) => story.id === 'gallery-home--home');

if (only.length > 0 && selected.length === 0) {
  throw new Error(`BEERCSS_STORY matched no story: ${only.join(', ')}.`);
}

/**
 * Blazor replaces a component that throws with its error banner, and the layout's <Beer> root
 * survives, so the root check in `openStory` would not notice: the capture would quietly become a
 * picture of the error. Two select baselines were exactly that before those stories stopped passing
 * a null model to EditForm.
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
async function openStory(page: Page, story: Story, capture: Capture): Promise<void> {
  const storyId = story.id;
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

  // A file input has no value until a file is chosen, so the kinds that show a chosen file pick it
  // here: the field only shows a name once its input holds a file.
  await chooseFiles(page, story.kind);

  // The WebAssembly app finishes its first render after load; give the final layout a beat to settle.
  await page.waitForTimeout(150);

  await page.evaluate(freezeMedia);
  await page.evaluate(freezeAnimatedImages);

  // Last thing before the capture: a crashed render must fail the story, never become a baseline.
  await failOnErrorBanner(page, storyId);
}

for (const story of selected) {
  for (const capture of capturesFor(story)) {
    test(captureTitle(story, capture), { tag: captureTag(capture) }, async ({ page }, testInfo) => {
      // The viewport belongs to the profile, so it is set before the first render rather than after.
      await page.setViewportSize(capture.viewport);
      await openStory(page, story, capture);

      if (capture.fullPage && story.id === 'gallery-home--home' && process.env.CI) {
        const fs = await import('node:fs/promises');
        const snapshot = () => page.evaluate(() => {
          const els = [...document.querySelectorAll('body *')].map((el, index) => {
            const r = el.getBoundingClientRect();
            const s = getComputedStyle(el);
            return {
              index, tag: el.tagName, id: el.id, cls: String(el.className).slice(0, 80),
              text: (el.textContent ?? '').trim().slice(0, 30),
              top: r.top, bottom: r.bottom, height: r.height, width: r.width,
              mt: s.marginTop, mb: s.marginBottom, pt: s.paddingTop, pb: s.paddingBottom,
              display: s.display, position: s.position,
              open: el instanceof HTMLDetailsElement ? el.open : null,
            };
          });
          const main = document.querySelector('.preview-story-area .beer main');
          const begin = document.querySelector('#begin');
          const section = document.querySelector('#waves-and-ripples');
          return {
            scrollHeight: document.documentElement.scrollHeight,
            bodyHeight: document.body.getBoundingClientRect().height,
            mainHeight: main?.getBoundingClientRect().height,
            mainBottom: main?.getBoundingClientRect().bottom,
            beginHeight: begin?.getBoundingClientRect().height,
            beginBottom: begin?.getBoundingClientRect().bottom,
            sectionHeight: section?.getBoundingClientRect().height,
            sectionBottom: section?.getBoundingClientRect().bottom,
            count: els.length,
            els,
          };
        });
        const before = await snapshot();
        await page.screenshot({ fullPage: true, animations: 'disabled' });
        const after = await snapshot();
        const diffs = [];
        for (let i = 0; i < Math.min(before.els.length, after.els.length); i++) {
          const a = before.els[i];
          const b = after.els[i];
          const changed: Record<string, unknown> = {};
          for (const key of ['top', 'bottom', 'height', 'width', 'mt', 'mb', 'pt', 'pb', 'display', 'position', 'open', 'tag', 'id', 'cls', 'text'] as const) {
            if (a[key] !== b[key]) changed[key] = [a[key], b[key]];
          }
          if (Object.keys(changed).length > 0) {
            diffs.push({ index: i, changed });
          }
        }
        const summarize = (s: typeof before) => ({
          scrollHeight: s.scrollHeight, bodyHeight: s.bodyHeight,
          mainHeight: s.mainHeight, mainBottom: s.mainBottom,
          beginHeight: s.beginHeight, beginBottom: s.beginBottom,
          sectionHeight: s.sectionHeight, sectionBottom: s.sectionBottom, count: s.count,
        });
        await fs.writeFile(
          testInfo.outputPath('diff.json'),
          JSON.stringify({ before: summarize(before), after: summarize(after), diffs }, null, 2),
        );
        throw new Error('diagnostic');
      }

      // Playwright retries the screenshot until two consecutive captures match, so a frame taken
      // mid-render can never become a baseline. Full-page captures are tall enough that two
      // consecutive captures can exceed the 5 s default, so they get a longer budget.
      await expect(page).toHaveScreenshot(baselineName(story, capture), {
        fullPage: capture.fullPage,
        timeout: capture.fullPage ? 30_000 : 5_000,
      });
    });
  }
}
