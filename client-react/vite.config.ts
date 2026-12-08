import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// The application (ADR 0003) serves the API during development on this address.
const applicationUrl = process.env.CALORIES_COUNTER_URL ?? 'http://localhost:5053'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react(), tailwindcss()],
  // The built app is served by the application from its wwwroot (ADR 0009).
  build: {
    outDir: '../api-dotnet/CaloriesCounter/wwwroot',
    emptyOutDir: true,
  },
  server: {
    proxy: {
      '/api': applicationUrl,
    },
  },
})
