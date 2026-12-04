import type { Page } from '@playwright/test';

/** The file a capture hands to a story's file input: the browser needs its bytes, not a path. */
interface SampleFile {
  name: string;
  mimeType: string;
  buffer: Buffer;
}

/**
 * The file each story kind chooses before its capture. A file input has no value until a file is
 * picked, and BeerCSS's field shows nothing until then, so a FileField story would otherwise capture
 * an empty field: `beer.js` mirrors the chosen names into the read-only text input beside the hidden
 * input, and there is nothing to mirror. A kind left out here keeps that untouched, empty state.
 *
 * The bytes are irrelevant to the rendering, so a line of text is enough; the name is what the field
 * shows, and it is the same file the story seeds `FileName` with.
 */
const sampleFilesByKind: ReadonlyMap<string, SampleFile> = new Map([
  [
    'Components/Inputs/File',
    {
      name: 'file.txt',
      mimeType: 'text/plain',
      buffer: Buffer.from('The file a visitor picked.\n'),
    },
  ],
]);

/**
 * Picks the kind's sample file in every file input the story rendered, then waits until each field
 * shows the name. The twin is filled by the input's `change` handler and by Blazor's render of the
 * story's `FileName`, so capturing straight after the selection could catch the empty field.
 */
export async function chooseFiles(page: Page, kind: string): Promise<void> {
  const file = sampleFilesByKind.get(kind);
  if (!file) return;

  const inputs = page.locator('.field > input[type="file"]');
  const count = await inputs.count();
  for (let index = 0; index < count; index++) {
    await inputs.nth(index).setInputFiles(file);
  }

  await page.waitForFunction(
    (name) =>
      [...document.querySelectorAll<HTMLInputElement>('.field > input[type="file"]')].every(
        (input) => {
          const twin = input.nextElementSibling;

          return (
            twin instanceof HTMLInputElement && twin.type === 'text' && twin.value === name
          );
        },
      ),
    file.name,
    { timeout: 30_000 },
  );
}
