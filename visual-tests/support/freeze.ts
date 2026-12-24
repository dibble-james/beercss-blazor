/**
 * Chromium on the CI image resolves the generic `monospace` family in two steps: layout first uses
 * DejaVu Sans Mono, then a full-page capture rasterizes the page with Liberation Mono. The swap
 * changes code line boxes and makes the Gallery/Home page 3 px taller during the first capture, so
 * the screenshot retries and times out. Pin the family the baselines use before capturing.
 */
export function pinMonospaceFont(): void {
  const style = document.createElement('style');
  style.textContent =
    'code, kbd, pre, samp, tt { font-family: "Liberation Mono", monospace !important; }';
  document.head.append(style);
}

/**
 * A stylesheet cannot stop a playing video, and the shapes story embeds one. Pausing and rewinding
 * every media element pins it to a single frame, so the capture no longer depends on how far
 * playback happened to get.
 */
export async function freezeMedia(): Promise<void> {
  const media = [...document.querySelectorAll<HTMLMediaElement>('video, audio')];
  for (const element of media) {
    element.autoplay = false;
    element.loop = false;
    element.pause();
    if (element.readyState < 1) continue;
    element.currentTime = 0;
    await new Promise<void>((resolve) => {
      if (!element.seeking) return resolve();
      element.addEventListener('seeked', () => resolve(), { once: true });
    });
  }
}

/**
 * CSS cannot stop animation inside an SVG used as a mask or background: the shapes story masks
 * with a loading-indicator.svg whose path is morphed by a SMIL <animate> element, and that keeps
 * repainting no matter what the stylesheet says. Replacing those images with a copy that has the
 * animation elements removed pins them to their first frame.
 */
export async function freezeAnimatedImages(): Promise<void> {
  const rules: string[] = [];
  const frozen = new Map<string, string | null>();

  async function freezeSource(source: string): Promise<string | null> {
    if (frozen.has(source)) return frozen.get(source) ?? null;

    let data: string | null = null;
    if (/\.svg(\?|$)/i.test(source)) {
      try {
        const text = await (await fetch(source)).text();
        const still = text
          .replace(/<animate[\s\S]*?(?:\/>|<\/animate>)/gi, '')
          .replace(/<animateTransform[\s\S]*?(?:\/>|<\/animateTransform>)/gi, '')
          .replace(/<animateMotion[\s\S]*?(?:\/>|<\/animateMotion>)/gi, '');
        data = 'data:image/svg+xml;charset=utf-8,' + encodeURIComponent(still);
      } catch {
        // Leave a cross-origin or missing image alone.
      }
    }
    frozen.set(source, data);
    return data;
  }

  for (const element of document.querySelectorAll<HTMLElement>('*')) {
    const style = getComputedStyle(element);
    for (const property of ['maskImage', 'backgroundImage'] as const) {
      const value = property === 'maskImage' ? style.maskImage : style.backgroundImage;
      const url = /url\("?'?([^"')]+)"?'?\)/.exec(value ?? '');
      if (!url) continue;

      const data = await freezeSource(url[1]);
      if (!data) continue;

      const index = rules.length;
      element.setAttribute('data-frozen-image', String(index));
      const cssProperty = property === 'maskImage' ? 'mask-image' : 'background-image';
      rules.push(`[data-frozen-image="${index}"]{${cssProperty}:url("${data}")!important}`);
    }
  }

  // getComputedStyle does not expose every pseudo-element, notably `::-webkit-progress-value`, so
  // read the stylesheet rules too: BeerCSS puts the wavy progress mask on that pseudo-element and
  // on `::after`, where a computed-style pass alone would miss the measured bar. Its rules are
  // nested inside `:is(.beer, beer-css)`, so nested selectors need their parent resolved.
  const seen = new Set<string>();
  async function freezeRule(rule: CSSStyleRule, selector: string, base: string): Promise<void> {
    if (!selector.includes('::')) return;

    for (const property of ['maskImage', 'backgroundImage'] as const) {
      const value = rule.style.getPropertyValue(
        property === 'maskImage' ? 'mask-image' : 'background-image',
      );
      const url = /url\("?'?([^"')]+)"?'?\)/.exec(value ?? '');
      if (!url) continue;

      let source: string;
      try {
        source = new URL(url[1], base).href;
      } catch {
        continue;
      }
      const data = await freezeSource(source);
      if (!data) continue;

      const cssProperty = property === 'maskImage' ? 'mask-image' : 'background-image';
      const cssRule = `${selector}{${cssProperty}:url("${data}")!important}`;
      if (seen.has(cssRule)) continue;
      seen.add(cssRule);
      rules.push(cssRule);
    }
  }

  function resolveSelector(selector: string, parent: string): string {
    if (!parent) return selector;
    if (selector.includes('&')) return selector.replace(/&/g, `:is(${parent})`);
    return `${parent} ${selector}`;
  }

  async function freezeRules(
    list: CSSRuleList | undefined,
    base: string,
    parent = '',
  ): Promise<void> {
    if (!list) return;
    for (const rule of list) {
      if (rule instanceof CSSStyleRule) {
        const selector = resolveSelector(rule.selectorText, parent);
        await freezeRule(rule, selector, base);
        const nested = (rule as CSSGroupingRule).cssRules;
        if (nested) await freezeRules(nested, base, selector);
      } else {
        // Grouping rules such as @media do not add a selector level.
        const nested = (rule as CSSGroupingRule).cssRules;
        if (nested) await freezeRules(nested, base, parent);
      }
    }
  }

  for (const sheet of document.styleSheets) {
    try {
      await freezeRules(sheet.cssRules, sheet.href ?? document.baseURI);
    } catch {
      // Leave a cross-origin stylesheet alone.
    }
  }

  if (rules.length === 0) return;

  const style = document.createElement('style');
  style.textContent = rules.join('\n');
  document.head.append(style);
}
