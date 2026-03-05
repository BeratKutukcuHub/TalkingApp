import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react-swc'
import { visualizer } from 'rollup-plugin-visualizer'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  build: {
    rollupOptions: {
      plugins:
        process.env.ANALYZE === 'true'
          ? [
              visualizer({
                filename: 'dist/stats.html',
                template: 'treemap',
                gzipSize: true,
                brotliSize: true,
                open: false,
              }),
            ]
          : [],
      output: {
        manualChunks(id) {
          if (!id.includes('node_modules')) {
            return;
          }

          if (id.includes('recharts')) {
            return 'vendor-recharts';
          }

          if (
            id.includes('d3-') ||
            id.includes('victory-vendor') ||
            id.includes('eventemitter3') ||
            id.includes('es-toolkit')
          ) {
            return 'vendor-recharts';
          }

          if (id.includes('react-router') || id.includes('@remix-run')) {
            return 'vendor-router';
          }

          if (id.includes('@reduxjs') || id.includes('react-redux')) {
            return 'vendor-state';
          }

          if (id.includes('lucide-react') || id.includes('react-icons')) {
            return 'vendor-icons';
          }

          if (id.includes('react') || id.includes('scheduler')) {
            return 'vendor-react';
          }

          return 'vendor-misc';
        },
      },
    },
  },
})
