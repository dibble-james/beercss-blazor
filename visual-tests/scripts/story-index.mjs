// Writes the story catalog the test matrix is built from, by asking the app itself.
//
// Blazing Story publishes `window.BlazingStory.getStoryIndex()`, which returns the same inventory its
// sidebar is built from: every story, docs page and custom page, keyed by the id that addresses it on
// its canvas. Reading it here, rather than parsing the story sources, means the ids, kinds and names
// in the test matrix are the ones the app actually contains.
//
// `global.setup.mjs` calls this at the start of every test run: Playwright has started the demo and
// has not yet loaded the specs, so the catalog is written from the app the run is about to capture.
// Running this file directly (`npm run stories`) does the same thing outside a run, publishing and
// serving the demo itself, for the tools that read the catalog without running the suite: editor test
// discovery and `playwright test --list` both do, and neither runs the setup hook. The file is
// gitignored, so a fresh clone has none until one of those writes it.
import { chromium } from '@playwright/test';
import { writeFileSync } from 'node:fs';
import path from 'node:path';
import { pathToFileURL } from 'node:url';
import {
  demoURL,
  localURL,
  publishDemo,
  repoRoot,
  startDemoServer,
  waitForDemo,
} from './demo.mjs';

const outputFile = path.join(repoRoot, 'visual-tests', 'stories.json');

/**
 * Asks the demo at `url` which stories it contains and writes them to `stories.json`, returning how
 * many there were. The caller is responsible for the demo being up: inside a run Playwright's
 * webServer has already published and served it.
 */
export async function writeStoryIndex(url) {
  const browser = await chromium.launch();
  try {
    const page = await browser.newPage();

    // The manager page boots the same Blazor app the canvases do; the API stays pending until it is up.
    await page.goto(url, { waitUntil: 'load', timeout: 60_000 });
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
      throw new Error(`The app at ${url} reported no stories to capture.`);
    }

    const entries = Object.fromEntries(
      stories.map(({ id, title, name, type }) => [id, { id, title, name, type }]),
    );

    writeFileSync(outputFile, JSON.stringify({ v: index.v, entries }, null, 2) + '\n');

    return stories.length;
  } finally {
    await browser.close();
  }
}

async function main() {
  let server;
  try {
    if (!demoURL) {
      await publishDemo();
      server = startDemoServer();
      await waitForDemo(server);
    }

    const count = await writeStoryIndex(localURL);

    console.log(`Wrote ${count} stories to ${path.relative(repoRoot, outputFile)}.`);
  } finally {
    // A caller that starts the demo again (the test run does, on the same port) has to find it free,
    // so wait for the server to be gone rather than only for the signal to be sent.
    if (server) {
      const exited = new Promise((resolve) => server.once('exit', resolve));
      server.kill();
      if (server.exitCode === null) await exited;
    }
  }
}

// Only the direct invocation publishes and serves a demo of its own; importing this module for
// `writeStoryIndex`, as the global setup does, must not start a second server.
if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  await main();
}
