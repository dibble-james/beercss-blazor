import { expect, test, type Locator, type Page } from '@playwright/test';

// The consumer-facing side of #149: `beer.min.js` changes a few page elements that Blazor renders,
// so these checks pin what a user can see with the `<Beer>`-loaded `beer.min.js`: the root mode
// class, the native indeterminate Progress markup, the Slider track value, the Button and Chip
// ripple child, and the system theme palette. They do not pin the accepted limits or the script's
// other inline writes. The storybook layout's `<Beer>` loads the bundled scoped stylesheet and
// `beer.min.js` by default, so the checks run against the same files consumers get; no story or
// page is added. The spec is untagged on purpose: the light CI job runs it once and the dark job
// (`--grep @dark`) skips it.

/** Opens a story's canvas and waits until its `<Beer>` root has rendered. */
async function openCanvas(page: Page, storyId: string, theme?: 'dark'): Promise<void> {
  const mode = theme === 'dark' ? '&theme=dark' : '';
  await page.goto(`/iframe.html?id=${encodeURIComponent(storyId)}&viewMode=story${mode}`, {
    waitUntil: 'load',
    timeout: 60_000,
  });
  await page.waitForFunction(() => Boolean(document.querySelector('.beer')), null, {
    timeout: 60_000,
  });
}

/** Presses the centre of an element with the mouse and reports whether it had a box. */
async function pressCentreDown(page: Page, target: Locator): Promise<boolean> {
  const box = await target.boundingBox();
  if (!box) return false;
  await page.mouse.move(box.x + box.width / 2, box.y + box.height / 2);
  await page.mouse.down();
  return true;
}

/** Presses the centre of an element and reports whether the press added a `.ripple-js` child. */
async function pressAddsRipple(page: Page, target: Locator): Promise<boolean> {
  if (!(await pressCentreDown(page, target))) return false;
  const added = (await target.locator(':scope > .ripple-js').count()) === 1;
  await page.mouse.up();
  return added;
}

test.describe('BeerCSS script and Blazor', () => {
  test('Beer Mode owns the root class and the script-owned body class does not change it', async ({
    page,
  }) => {
    // The layout renders <Beer Mode="Dark"> from theme=dark while iframe.html keeps body.light,
    // the kind of class beer.min.js writes. The dark root and palette must win.
    await openCanvas(page, 'components-progress--default', 'dark');
    const dark = await page.evaluate(() => {
      const root = document.querySelector('.beer')!;
      const style = getComputedStyle(root);
      return {
        rootClass: root.className,
        bodyClass: document.body.className,
        colorScheme: style.colorScheme,
      };
    });
    expect(dark.bodyClass).toContain('light');
    expect(dark.rootClass.split(/\s+/)).toContain('dark');
    expect(dark.rootClass.split(/\s+/)).not.toContain('light');
    expect(dark.colorScheme).toBe('dark');

    // A light canvas stays light when body carries dark.
    await openCanvas(page, 'components-progress--default');
    await page.evaluate(() => document.body.classList.add('dark'));
    const light = await page.evaluate(() => {
      const root = document.querySelector('.beer')!;
      return { rootClass: root.className, colorScheme: getComputedStyle(root).colorScheme };
    });
    expect(light.rootClass.split(/\s+/)).toContain('light');
    expect(light.colorScheme).toBe('light');
  });

  test('an indeterminate Progress renders no value attribute', async ({ page }) => {
    await openCanvas(page, 'components-progress--default');
    const progress = page.locator('progress');
    await expect(progress).toHaveCount(1);
    await expect(progress).toHaveAttribute('max', '100');
    expect(await progress.evaluate((element) => element.hasAttribute('value'))).toBe(false);
  });

  test('Slider updates its track after a user input event', async ({ page }) => {
    await openCanvas(page, 'components-inputs-slider--default');
    const slider = page.locator('label.slider');
    const input = slider.locator('input[type="range"]');
    const trackValue = () =>
      slider.evaluate((element) =>
        (element as HTMLElement).style.getPropertyValue('--_value1').replace(/['"]/g, '').trim(),
      );

    // beer.min.js fills the track variables once it has loaded.
    await expect.poll(trackValue, { timeout: 15_000 }).toBe(await input.inputValue());

    const before = await input.inputValue();
    await input.focus();
    await page.keyboard.press('ArrowRight');
    await expect(input).not.toHaveValue(before);
    const after = await input.inputValue();

    await expect.poll(trackValue).toBe(after);
  });

  for (const { name, storyId } of [
    { name: 'Button', storyId: 'components-buttons-button--wave-and-ripple' },
    { name: 'Chip', storyId: 'components-chip--wave-and-ripple' },
  ]) {
    test(`${name} with Ripple gets a script-owned ripple child on press and Space and loses it at animation end`, async ({
      page,
    }) => {
      await openCanvas(page, storyId);
      const control = page.locator('.beer').getByRole('button', { name: 'Ripple', exact: true });
      await expect(control).toHaveCount(1);
      const ripple = control.locator(':scope > .ripple-js');

      // beer.min.js attaches its press listeners shortly after it loads.
      await expect.poll(() => pressAddsRipple(page, control), { timeout: 15_000 }).toBe(true);

      // The child removes itself when its animation ends.
      await expect(ripple).toHaveCount(0);

      // A pointer press adds one child, and Space does the same for the focused control.
      expect(await pressCentreDown(page, control)).toBe(true);
      await expect(ripple).toHaveCount(1);
      await page.mouse.up();
      await expect(ripple).toHaveCount(0);

      await control.focus();
      await page.keyboard.press('Space');
      await expect(ripple).toHaveCount(1);
      await expect(ripple).toHaveCount(0);
    });
  }

  test('BeerMode.System follows prefers-color-scheme and ignores the body class', async ({
    page,
  }) => {
    await openCanvas(page, 'examples-theming--system-theme');
    const system = page.locator('.beer.system');
    await expect(system).toHaveCount(1);
    const palette = () =>
      system.evaluate((element) =>
        getComputedStyle(element).getPropertyValue('--primary').trim(),
      );

    await page.emulateMedia({ colorScheme: 'light' });
    await expect.poll(palette).not.toBe('');
    const light = await palette();

    await page.emulateMedia({ colorScheme: 'dark' });
    await expect.poll(palette).not.toBe(light);
    const dark = await palette();
    expect(await system.getAttribute('class')).toContain('system');
    expect(await page.evaluate(() => document.body.className)).toContain('light');

    await page.emulateMedia({ colorScheme: 'light' });
    await expect.poll(palette).toBe(light);

    // A stale script-owned body.dark class does not change the light palette.
    await page.evaluate(() => document.body.classList.add('dark'));
    await page.waitForTimeout(100);
    expect(await palette()).toBe(light);
    expect(await system.getAttribute('class')).not.toContain('light');
    expect(dark).not.toBe(light);
  });
});
