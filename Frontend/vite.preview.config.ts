import { defineConfig } from 'vite';
import vue from '@vitejs/plugin-vue';
import path from 'path';
import cssInjectedByJsPlugin from 'vite-plugin-css-injected-by-js';
import UnoCSS from 'unocss/vite';

// 只用来在本地调样式：不把 vue 换成宿主全局变量
export default defineConfig({
  plugins: [
    vue({ template: { compilerOptions: { hoistStatic: false } } }),
    UnoCSS({ mode: 'vue-scoped' }),
    cssInjectedByJsPlugin(),
  ],
  server: { port: 5179, cors: true },
  build: {
    lib: {
      entry: path.resolve(__dirname, 'preview/main.ts'),
      name: 'Preview',
      formats: ['es'],
      fileName: () => 'preview.js',
    },
  },
});
