import { defineConfig } from "umi";

export default defineConfig({
  routes: [
    { path: "/", component: "index" },
    { path: "/join", component: "join" },
    { path: "/WalletAggr", component: "WalletAggr" },
    { path: "/CompanyManager", component: "companyManager" },
  ],
  access: {},
  request: {},
  initialState: {},
  model: {},
  proxy: {
    '/api/': {
      target: 'http://localhost:10280',
      changeOrigin: true,
    },
  },
  npmClient: 'npm',
});
