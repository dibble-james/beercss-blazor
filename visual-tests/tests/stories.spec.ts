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

const selected = only.length > 0 ? stories.filter((story) => only.includes(story.id)) : stories;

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
        const path = testInfo.outputPath('probe.json');
        const cdp = await page.context().newCDPSession(page);
        const results: unknown[] = [];
        const jsMetrics = () => page.evaluate(() => ({
          scrollHeight: document.documentElement.scrollHeight,
          bodyOffsetHeight: document.body.offsetHeight,
          innerMainHeight: document.querySelector('.preview-story-area .beer main')?.getBoundingClientRect().height,
          animStates: document.getAnimations().map((a) => `${(a as CSSAnimation).animationName}:${a.playState}:${a.currentTime}`),
        }));
        const layoutMetrics = async () => {
          const m = await cdp.send('Page.getLayoutMetrics');
          return {
            contentSize: m.contentSize,
            cssContentSize: m.cssContentSize,
            layoutViewport: m.layoutViewport,
          };
        };
        const record = async (label: string, action: () => Promise<Buffer>) => {
          const jsBefore = await jsMetrics();
          const lmBefore = await layoutMetrics();
          const buffer = await action();
          const lmAfter = await layoutMetrics();
          const jsAfter = await jsMetrics();
          results.push({
            label,
            png: [buffer.readUInt32BE(16), buffer.readUInt32BE(20)],
            bytes: buffer.length,
            jsBefore, lmBefore, lmAfter, jsAfter,
          });
          await fs.writeFile(path, JSON.stringify(results, null, 2));
        };
        await record('simple-1', () => page.screenshot({ fullPage: true, animations: 'disabled' }));
        await record('simple-2', () => page.screenshot({ fullPage: true, animations: 'disabled' }));
        await record('config-1', () => page.screenshot({ fullPage: true, animations: 'disabled', caret: 'hide', scale: 'css' }));
        await record('config-2', () => page.screenshot({ fullPage: true, animations: 'disabled', caret: 'hide', scale: 'css' }));
        await page.evaluate(() => new Promise((resolve) => requestAnimationFrame(() => requestAnimationFrame(resolve))));
        await record('config-raf', () => page.screenshot({ fullPage: true, animations: 'disabled', caret: 'hide', scale: 'css' }));
        await record('running-cdp', async () => {
          const m = await layoutMetrics();
          const shot = await cdp.send('Page.captureScreenshot', {
            format: 'png',
            clip: { x: 0, y: 0, width: 1280, height: m.cssContentSize.height, scale: 1 },
            captureBeyondViewport: true,
          });
          return Buffer.from(shot.data, 'base64');
        });
        await record('cancelled-cdp', async () => {
          const cancelled = await page.evaluate(() => {
            const set = new Set<Animation>();
            for (const a of document.getAnimations()) {
              if (!a.effect || a.playbackRate === 0) continue;
              if (!Number.isFinite(a.effect.getComputedTiming().endTime)) { a.cancel(); set.add(a); }
            }
            return (window as unknown as { __diagAnimations: Animation[] }).__diagAnimations = [...set];
          });
          void cancelled;
          const m = await layoutMetrics();
          const shot = await cdp.send('Page.captureScreenshot', {
            format: 'png',
            clip: { x: 0, y: 0, width: 1280, height: m.cssContentSize.height, scale: 1 },
            captureBeyondViewport: true,
          });
          await page.evaluate(() => {
            for (const a of (window as unknown as { __diagAnimations: Animation[] }).__diagAnimations) a.play();
          });
          return Buffer.from(shot.data, 'base64');
        });
      }

      // Playwright retries the screenshot until two consecutive captures match, so a frame taken
      // mid-render can never become a baseline. Full-page captures are tall enough that two
      // consecutive captures can exceed the 5 s default, so they get a longer budget.
      try {
        await expect(page).toHaveScreenshot(baselineName(story, capture), {
          fullPage: capture.fullPage,
          timeout: capture.fullPage ? 30_000 : 5_000,
        });
      } catch (error) {
        if (capture.fullPage && story.id === 'gallery-home--home' && process.env.CI) {
          const fs = await import('node:fs/promises');
          const metrics = await page.evaluate(() => {
            const rect = (selector: string) => {
              const el = document.querySelector(selector);
              if (!el) return null;
              const r = el.getBoundingClientRect();
              const s = getComputedStyle(el);
              return {
                top: r.top, bottom: r.bottom, height: r.height,
                padding: s.padding, margin: s.margin, overflow: s.overflow,
                fontFamily: s.fontFamily, fontSize: s.fontSize, lineHeight: s.lineHeight,
              };
            };
            const animations = document.getAnimations().map((a) => {
              const effect = a.effect as KeyframeEffect | null;
              const target = effect?.target as Element | null;
              return {
                name: (a as CSSAnimation).animationName, playState: a.playState, currentTime: a.currentTime,
                pseudo: effect?.pseudoElement ?? null,
                tag: target ? target.tagName : null,
                cls: target ? String(target.className).slice(0, 80) : null,
              };
            });
            return {
              dpr: devicePixelRatio, innerWidth, innerHeight,
              scrollHeight: document.documentElement.scrollHeight,
              bodyScrollHeight: document.body.scrollHeight,
              bodyOffsetHeight: document.body.offsetHeight,
              bodyClientHeight: document.body.clientHeight,
              htmlOffsetHeight: document.documentElement.offsetHeight,
              htmlClientHeight: document.documentElement.clientHeight,
              rootScrollWidth: document.documentElement.scrollWidth,
              fontsStatus: document.fonts.status,
              outerMain: rect('main.no-padding'),
              beer: rect('.preview-story-area .beer'),
              innerMain: rect('.preview-story-area .beer main'),
              begin: rect('#begin'),
              lastSection: rect('#waves-and-ripples'),
              lastHeading: rect('#waves-and-ripples h4'),
              lastNav: rect('#waves-and-ripples-example nav'),
              lastButton: rect('#waves-and-ripples-example button'),
              animations,
            };
          });
          const snapshot = () => page.evaluate(() =>
            [...document.querySelectorAll('body *')].map((el) => {
              const r = el.getBoundingClientRect();
              return {
                key: `${el.tagName}#${el.id}.${String(el.className).slice(0, 40)}`,
                top: r.top, bottom: r.bottom, height: r.height, width: r.width,
              };
            }),
          );
          const shots = [];
          let previous = await snapshot();
          for (let i = 0; i < 4; i++) {
            const before = await page.evaluate(() => ({
              scrollHeight: document.documentElement.scrollHeight,
              bodyScrollHeight: document.body.scrollHeight,
              bodyOffsetHeight: document.body.offsetHeight,
              innerMainHeight: document.querySelector('.preview-story-area .beer main')?.getBoundingClientRect().height,
            }));
            const buffer = await page.screenshot({ fullPage: true, animations: 'disabled' });
            const after = await snapshot();
            const changed = [];
            for (let j = 0; j < Math.min(previous.length, after.length); j++) {
              const a = previous[j];
              const b = after[j];
              if (Math.abs(a.top - b.top) > 0.001 || Math.abs(a.height - b.height) > 0.001) {
                changed.push({ key: b.key, beforeTop: a.top, top: b.top, beforeHeight: a.height, height: b.height });
              }
            }
            shots.push({
              width: buffer.readUInt32BE(16),
              height: buffer.readUInt32BE(20),
              before,
              changed: changed.slice(0, 40),
              changedCount: changed.length,
            });
            previous = after;
            await page.waitForTimeout(50);
          }
          const name = capture.id === 'default' ? `${story.id}.png` : `${story.id}--${capture.id}.png`;
          await fs.writeFile(
            testInfo.outputPath('diagnostics.json'),
            JSON.stringify({ error: String(error), snapshot: name, metrics, shots }, null, 2),
          );
        }
        throw error;
      }
    });
  }
}
