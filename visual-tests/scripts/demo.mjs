// Publishes the story app and serves the published output as static files, for Playwright's
// webServer and for the story index generator. The app is a Blazor WebAssembly project, so the
// published output is a folder of static files, but Chromium still needs a real http origin: it
// cannot run the runtime from file://. Serving the publish output keeps baselines tied to the assets
// that ship.
import { spawn } from 'node:child_process';
import { createRequire } from 'node:module';
import { existsSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const require = createRequire(import.meta.url);

export const repoRoot = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../..');
export const publishDirectory = path.join(repoRoot, '.demo-publish');
// `playwright.config.ts` reads the same variable for its readiness poll and baseURL, so the server and
// the run cannot end up on different ports.
export const port = process.env.BEERCSS_DEMO_PORT ?? '4173';

/** A demo the caller already has running, which skips publishing and serving entirely. */
export const demoURL = process.env.BEERCSS_DEMO_URL?.replace(/\/+$/, '');

/** The origin the demo answers on, whether it was published here or elsewhere. */
export const localURL = demoURL ?? `http://127.0.0.1:${port}`;

function resolveDotnet() {
  const host = process.env.DOTNET_HOST_PATH;
  if (host && existsSync(host)) return host;

  return 'dotnet';
}

export async function publishDemo() {
  await new Promise((resolve, reject) => {
    const publish = spawn(
      resolveDotnet(),
      [
        'publish',
        path.join(repoRoot, 'BeerCss.Blazor.Stories'),
        '--configuration',
        'Release',
        '--output',
        publishDirectory,
        '--nologo',
      ],
      { cwd: repoRoot, stdio: 'inherit', env: { ...process.env, DOTNET_CLI_TELEMETRY_OPTOUT: '1' } },
    );

    publish.on('error', reject);
    publish.on('exit', (code) =>
      code === 0
        ? resolve()
        : reject(new Error(`dotnet publish of the story demo failed with exit code ${code}`)),
    );
  });
}

/** Starts the static server over the published output and returns its child process. */
export function startDemoServer() {
  return spawn(
    process.execPath,
    [
      require.resolve('http-server/bin/http-server'),
      path.join(publishDirectory, 'wwwroot'),
      '--address',
      '127.0.0.1',
      '--port',
      port,
      '--silent',
    ],
    { stdio: 'inherit' },
  );
}

/** Resolves once the demo answers, rejects if the server exits or never does. */
export async function waitForDemo(server) {
  const exited = new Promise((_, reject) =>
    server.once('exit', (code) => reject(new Error(`The demo server exited with code ${code}.`))),
  );
  // The other side of the race below settles first in the normal case, and an unobserved rejection
  // would end the process when the server is deliberately stopped afterwards.
  exited.catch(() => {});

  const ready = (async () => {
    for (let attempt = 0; attempt < 300; attempt += 1) {
      try {
        const response = await fetch(localURL);
        if (response.ok) return;
      } catch {
        // Not listening yet.
      }
      await new Promise((resolve) => setTimeout(resolve, 200));
    }

    throw new Error(`The demo did not answer at ${localURL}.`);
  })();

  await Promise.race([ready, exited]);
}
