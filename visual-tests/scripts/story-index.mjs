// Writes the story catalog the test matrix is built from, by asking the app itself.
//
// Blazing Story publishes `window.BlazingStory.getStoryIndex()`, which returns the same inventory its
// sidebar is built from: every story, docs page and custom page, keyed by the id that addresses it on
// its canvas. Reading it here, rather than parsing the story sources, means the ids, kinds and names
// in the test matrix are the ones the app actually contains.
//
// This has to run before `playwright test`: Playwright loads the test files (and so the catalog) before
// it starts its webServer, so the catalog cannot be produced from inside the run.
import { chromium } from '@playwright/test';
import { writeFileSync } from 'node:fs';
import path from 'node:path';
import {
  demoURL,
  localURL,
  publishDemo,
  repoRoot,
  startDemoServer,
  waitForDemo,
} from './demo.mjs';

const outputFile = path.join(repoRoot, 'visual-tests', 'stories.json');

let server;
if (!demoURL) {
  await publishDemo();
  server = startDemoServer();
  await waitForDemo(server);
}

let browser;
try {
  browser = await chromium.launch();
  const page = await browser.newPage();

  // The manager page boots the same Blazor app the canvases do; the API stays pending until it is up.
  await page.goto(localURL, { waitUntil: 'load', timeout: 60_000 });
  await page.waitForFunction(() => typeof window.BlazingStory !== 'undefined', null, {
    timeout: 60_000,
  });

  const index = await page.evaluate(() => window.BlazingStory.getStoryIndex());

  // Docs and custom pages are reported with their own type and are not captured, so they are left
  // out of the catalog rather than filtered again by every consumer.
  const stories = Object.values(index.entries)
    .filter((entry) => entry.type === 'story')
    .sort((a, b) => (a.id < b.id ? -1 : a.id > b.id ? 1 : 0));

  if (stories.length === 0) {
    throw new Error(`The app at ${localURL} reported no stories to capture.`);
  }

  const entries = Object.fromEntries(
    stories.map(({ id, title, name, type }) => [id, { id, title, name, type }]),
  );

  writeFileSync(outputFile, JSON.stringify({ v: index.v, entries }, null, 2) + '\n');

  console.log(`Wrote ${stories.length} stories to ${path.relative(repoRoot, outputFile)}.`);
} finally {
  await browser?.close();

  // A caller that starts the demo again (the test run does, on the same port) has to find it free,
  // so wait for the server to be gone rather than only for the signal to be sent.
  if (server) {
    const exited = new Promise((resolve) => server.once('exit', resolve));
    server.kill();
    if (server.exitCode === null) await exited;
  }
}
