import { fileURLToPath, URL } from 'node:url'
import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import tailwindcss from '@tailwindcss/vite'

export default defineConfig(({ mode }) => {
    const isDev = mode === 'development'

    return {
        plugins: [vue(), tailwindcss()],
        publicDir: false,
        resolve: {
            alias: { '@': fileURLToPath(new URL('./Assets/Js', import.meta.url)) },
            extensions: ['.js', '.vue', '.json'],
        },
        build: {
            outDir: 'wwwroot/Assets',
            emptyOutDir: true,
            minify: !isDev,
            sourcemap: isDev,
            rolldownOptions: {
                input: { App: 'Assets/Js/App.js' },
                output: {
                    entryFileNames: '[name].min.js',
                    chunkFileNames: '[name]-[hash].js',
                    assetFileNames: '[name].min[extname]',
                },
            },
        },
    }
})
