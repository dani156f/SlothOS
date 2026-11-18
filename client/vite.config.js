import { fileURLToPath, URL } from 'node:url'
import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import tailwindcss from '@tailwindcss/vite'

// Builds the Vue app into ../SlothOS.Api/wwwroot, which the API serves.
//   npm run watch -> rebuilds on every save (unminified, with source maps)
//   npm run build -> minified build for deployment
export default defineConfig(({ mode }) => ({
    plugins: [vue(), tailwindcss()],
    resolve: {
        alias: { '@': fileURLToPath(new URL('./src', import.meta.url)) },
    },
    build: {
        outDir: '../SlothOS.Api/wwwroot',
        emptyOutDir: true,
        minify: mode !== 'development',
        sourcemap: mode === 'development',
    },
}))
