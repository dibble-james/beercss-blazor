import type { Story } from './stories';

/**
 * One way of capturing a story. A profile names the viewport it renders in, whether it captures the
 * whole scrollable page, and which story groups it covers.
 */
export interface Capture {
  /** Names the profile: 'default' keeps the plain baseline names, every other id becomes a suffix. */
  id: string;
  viewport: { width: number; height: number };
  fullPage: boolean;
  /**
   * The mode the canvas renders in, passed to the story as `theme=`. Left out for light, which is every
   * capture except the `dark` profile, so a light URL keeps the shape it has always had.
   */
  mode?: 'light' | 'dark';
  /**
   * The browser's preferred colour scheme, for a story that follows the operating system
   * (`BeerMode.System`). Left out for the light default the config sets; the dark profiles emulate dark
   * so such a story renders its dark palette in the dark captures.
   */
  colorScheme?: 'light' | 'dark';
  /** The `[Stories("Kind")]` groups this profile covers. Left out for the profile every story gets. */
  kinds?: ReadonlySet<string>;
}

/** The canonical viewport, and what the config renders in before a profile sets its own. */
export const defaultViewport = { width: 1280, height: 800 };

/**
 * The kinds captured full-page as well as at the fold: the Gallery home story and every Gallery
 * section.
 */
const fullPageKinds = new Set<string>([
  'Gallery/Home',
  'Gallery/App bars',
  'Gallery/Badges',
  'Gallery/Buttons',
  'Gallery/Cards',
  'Gallery/Checkboxes',
  'Gallery/Chips',
  'Gallery/Colors',
  'Gallery/Containers',
  'Gallery/Dialogs',
  'Gallery/Directions',
  'Gallery/Dividers',
  'Gallery/Expansions',
  'Gallery/Fieldsets',
  'Gallery/Grids',
  'Gallery/Icons',
  'Gallery/Inputs',
  'Gallery/Layouts',
  'Gallery/Lists',
  'Gallery/Media',
  'Gallery/Menus',
  'Gallery/Navigations',
  'Gallery/Pages',
  'Gallery/Progress',
  'Gallery/Radios',
  'Gallery/Responsive',
  'Gallery/Scrolls',
  'Gallery/Search',
  'Gallery/Selects',
  'Gallery/Shapes',
  'Gallery/Sliders',
  'Gallery/Snackbars',
  'Gallery/Spaces',
  'Gallery/Steppers',
  'Gallery/Switches',
  'Gallery/Tables',
  'Gallery/Tabs',
  'Gallery/Textareas',
  'Gallery/Toolbars',
  'Gallery/Tooltips',
  'Gallery/Typography',
  'Gallery/Waves and ripples',
]);

/**
 * The capture matrix. The first profile is canonical: every story is captured that way and its
 * baseline is named after the story alone, which is the name the committed baselines already have.
 *
 * A further profile only covers the kinds it names, so adding one costs nothing until a kind opts
 * in — and when a kind does, the first run fails on the missing baselines instead of approving them.
 */
export const captures: readonly Capture[] = [
  { id: 'default', viewport: defaultViewport, fullPage: false },
  {
    id: 'narrow',
    viewport: { width: 390, height: 844 },
    fullPage: true,
    // Opt a kind in by adding its `[Stories("Kind")]` name, and capture the new baselines from a
    // dispatch: that kind's stories then get a second capture. Text inputs are the layout-critical
    // start, because a field that is comfortable at 1280 wide is where a phone width shows up.
    kinds: new Set<string>(['Components/Inputs/Text']),
  },
  {
    // The whole scrollable page, for a story that is a page or gallery section rather than a
    // component. The canonical capture of such a story is its fold, which is what a reviewer compares
    // with the site's; this one is everything below it, so a section that falls off the fold is
    // captured and the side-by-side proof has the whole section.
    id: 'full',
    viewport: defaultViewport,
    fullPage: true,
    kinds: fullPageKinds,
  },
  {
    // Every story, in the other mode. Unlike the viewport axis the palette reaches each component
    // through the same tokens, so a dark bug can be anywhere and nothing gets opted in.
    id: 'dark',
    viewport: defaultViewport,
    fullPage: false,
    mode: 'dark',
    colorScheme: 'dark',
  },
  {
    // The full page in dark too: on a page or gallery story the sections below the fold are half of
    // what is being reviewed, and the `dark` profile above only reaches the first viewport.
    id: 'full-dark',
    viewport: defaultViewport,
    fullPage: true,
    mode: 'dark',
    colorScheme: 'dark',
    kinds: fullPageKinds,
  },
];

/** The captures a story is run for: the canonical one always, the rest only for their kinds. */
export function capturesFor(story: Story): Capture[] {
  return captures.filter((capture) => !capture.kinds || capture.kinds.has(story.kind));
}

/**
 * The baseline a capture compares against. The canonical profile is unsuffixed because that is the
 * name the committed baselines have; any other profile is suffixed with its id.
 */
export function baselineName(story: Story, capture: Capture): string {
  return capture.id === 'default' ? `${story.id}.png` : `${story.id}--${capture.id}.png`;
}

/** The test title for a capture: the canonical profile keeps the bare story id. */
export function captureTitle(story: Story, capture: Capture): string {
  return capture.id === 'default' ? `story ${story.id}` : `story ${story.id} (${capture.id})`;
}

/**
 * The Playwright tag the workflow matrix selects on. The token is declared here, beside the capture
 * that owns the mode, so the job's `--grep` cannot drift from the matrix it is splitting.
 */
export function captureTag(capture: Capture): string {
  return capture.mode === 'dark' ? '@dark' : '@light';
}
