// Writes the story catalog before Playwright collects the test files.
//
// Playwright starts its webServer and runs global setup before it loads the specs, so the catalog
// written here is the one `support/stories.ts` reads when it builds the test matrix: every run — a
// local one, a pull request, a baseline dispatch — is measured against the stories the app actually
// contains, with no committed list in between to go stale. `localURL` is the origin the demo was
// published on: `scripts/demo.mjs` derives it from the same settings `playwright.config.ts` uses for
// its readiness poll and `baseURL`.
import { localURL } from './scripts/demo.mjs';
import { writeStoryIndex } from './scripts/story-index.mjs';

export default async function globalSetup() {
  const count = await writeStoryIndex(localURL);

  console.log(`Story index: wrote ${count} stories from the app before the run.`);
}
