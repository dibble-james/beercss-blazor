// The JavaScript API a running Blazing Story app publishes, used by the story catalog test. Its shape
// is documented at https://blazingstory.github.io/docs/javascript-api.
interface BlazingStoryStoryIndexEntry {
  id: string;
  title: string;
  name: string;
  type: 'story' | 'docs';
}

interface BlazingStoryStoryIndex {
  v: number;
  entries: Record<string, BlazingStoryStoryIndexEntry>;
}

interface Window {
  BlazingStory?: {
    /** The app's inventory of stories, docs pages and custom pages; pending until the app is up. */
    getStoryIndex(): Promise<BlazingStoryStoryIndex>;
    /** Resolves once the displayed view has settled. */
    readyView(): Promise<void>;
  };
}
