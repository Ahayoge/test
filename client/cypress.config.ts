import { defineConfig } from 'cypress';
import { loadEnv } from 'vite';

const env = loadEnv('development', process.cwd());

export default defineConfig({
  env: {
    api_url: 'http://localhost:10000/api/v1'
  },
  e2e: {
    setupNodeEvents(on, config) {
      // implement node event listeners here
    },
    baseUrl: 'http://localhost:3000',
    defaultCommandTimeout: 40000
  }
});
