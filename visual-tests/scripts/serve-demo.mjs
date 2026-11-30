// Publishes the story app and serves the published output as static files on a fixed port, for
// Playwright's webServer.
import { publishDemo, startDemoServer } from './demo.mjs';

await publishDemo();

const server = startDemoServer();

for (const signal of ['SIGINT', 'SIGTERM']) {
  process.on(signal, () => server.kill(signal));
}

server.on('exit', (code) => process.exit(code ?? 0));
