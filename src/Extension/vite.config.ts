import { defineConfig } from "vite"

export default defineConfig({
  plugins: [],
  build: {
    rollupOptions: {
      input: {
        content: "./src/content.ts",
        options: "./src/options.html",
        options_script: "./src/options.ts",
        popup: "./src/popup.html",
        sw: "./src/sw.ts",
        injected: "./src/injected.ts",
      },
      output: {
        exports: "named",
        entryFileNames: "src/[name].js",
      },
    },
  },
})
