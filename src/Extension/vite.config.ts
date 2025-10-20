import { defineConfig } from "vite"

export default defineConfig({
  plugins: [],
  build: {
    rollupOptions: {
      preserveEntrySignatures: "strict",
      input: {
        content: "./src/content.ts",
        options: "./src/options.html",
        sw: "./src/sw.ts",
      },
      output: {
        exports: "named",
        entryFileNames: "src/[name].js",
      },
    },
  },
})
