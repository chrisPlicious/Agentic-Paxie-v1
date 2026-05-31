import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    host: "0.0.0.0",
    port: 5173,
    watch: {
      // Required for hot reload in Docker on Windows (WSL/bind mounts)
      usePolling: true,
      interval: 300,
    },
    proxy: {
      "/ai": {
        target: "http://python-ai:8000",
        changeOrigin: true,
        rewrite: (path) => path.replace(/^\/ai/, ""),
      },
      "/api": {
        target: "http://backend:5000",
        changeOrigin: true,
      },
    },
  },
});
