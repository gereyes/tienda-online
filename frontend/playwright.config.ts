import { defineConfig } from '@playwright/test';

export default defineConfig({
  testDir: 'e2e',
  timeout: 120_000,
  use: {
    baseURL: process.env['E2E_URL'] ?? 'http://localhost:8080',
    actionTimeout: 10_000,
    locale: 'es-MX',
    viewport: { width: 1280, height: 720 },
    video: { mode: 'on', size: { width: 1280, height: 720 } },
    // Pausa entre acciones para que el video se pueda seguir
    launchOptions: { slowMo: 400 },
  },
});
