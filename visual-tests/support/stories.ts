import { readFileSync } from 'node:fs';
import path from 'node:path';

export interface Story {
  /** Story id, which is also the baseline file name. */
  id: string;
  /** The `[Stories("Kind")]` group the story belongs to, called its title by the app. */
  kind: string;
  /** The `<Story Name="Name" />` entry inside that group. */
  name: string;
}

const storyIndexFile = path.join(__dirname, '..', 'stories.json');

/**
 * The story list, read from the catalog `scripts/story-index.mjs` writes out of the running app.
 * Nothing here parses the story sources: the app is the authority on which stories exist, what they
 * are called and what ids address them, so the matrix cannot drift from what the canvas renders.
 *
 * `global.setup.mjs` writes the file before Playwright loads this module, so a run always reads the
 * catalog it just generated. Nothing else writes it: the file is not committed, so anything that reads
 * it without running the suite — `playwright test --list`, editor test discovery — needs a run to have
 * happened first.
 */
function load(): Story[] {
  let index: BlazingStoryStoryIndex;
  try {
    // The generator writes the index in the shape the app reports it, docs pages already left out.
    index = JSON.parse(readFileSync(storyIndexFile, 'utf8')) as BlazingStoryStoryIndex;
  } catch {
    throw new Error(
      `Could not read '${storyIndexFile}'. It is written by global setup at the start of a run, so ` +
        `running the suite once ('npm test') creates it.`,
    );
  }

  const stories = Object.values(index.entries).map((entry) => ({
    id: entry.id,
    kind: entry.title,
    name: entry.name,
  }));

  if (stories.length === 0) {
    throw new Error(
      `'${storyIndexFile}' lists no stories. Running the suite once ('npm test') rewrites it.`,
    );
  }

  const seen = new Set<string>();
  const duplicates = new Set<string>();
  for (const story of stories) {
    if (seen.has(story.id)) duplicates.add(story.id);
    seen.add(story.id);
  }

  if (duplicates.size > 0) {
    throw new Error(`Duplicate story ids: ${[...duplicates].join(', ')}.`);
  }

  // The generator sorts, and sorting again keeps the test run and the written baselines reproducible
  // even if the file was edited by hand.
  return stories.sort((a, b) => (a.id < b.id ? -1 : a.id > b.id ? 1 : 0));
}

export const stories: Story[] = load();

export const baselinesDirectory = path.join(__dirname, '..', 'baselines');
