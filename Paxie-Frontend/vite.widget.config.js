import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

export default defineConfig({
  plugins: [react()],
  css: {
    postcss: "./postcss.widget.config.js",
  },
  build: {
    lib: {
      entry: "src/widget-entry.jsx",
      name: "PaxieWidget",
      formats: ["iife"],
      fileName: () => "widget",
    },
    outDir: "dist-widget",
    emptyOutDir: true,
    rollupOptions: {
      output: {
        inlineDynamicImports: true,
      },
    },
  },
  define: {
    "import.meta.env.VITE_AI_URL": JSON.stringify("https://ai.n-pax.com"),
    "import.meta.env.VITE_API_URL": JSON.stringify("https://ai.n-pax.com"),
    "import.meta.env.VITE_CSHARP_API_URL": JSON.stringify("https://ai.n-pax.com"),
    "process.env.NODE_ENV": JSON.stringify("production"),
  },
});
