import * as path from 'path';
import { defineConfig } from 'vite';
import svgr from 'vite-plugin-svgr';
import { visualizer } from 'rollup-plugin-visualizer';

import react from '@vitejs/plugin-react-swc';

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [react(), svgr(), visualizer({ open: true })],
  preview: {
    host: true,
    strictPort: true,
    port: 3000,
    cors: false
  },
  server: {
    host: true,
    strictPort: true,
    port: 3000
  },
  resolve: {
    alias: {
      '@assets': path.resolve(__dirname, './src/assets'),
      '@enums': path.resolve(__dirname, './src/enums'),
      '@navigation': path.resolve(__dirname, '/.src/navigation'),
      '@screens': path.resolve(__dirname, './src/screens'),
      '@features': path.resolve(__dirname, './src/features'),
      '@services': path.resolve(__dirname, './src/services'),
      '@shared': path.resolve(__dirname, './src/shared'),
      '@styles': path.resolve(__dirname, './src/styles'),
      '@types': path.resolve(__dirname, './src/types'),
      '@utils': path.resolve(__dirname, './src/utils'),
      '@generated': path.resolve(__dirname, './generated')
    }
  }
});
