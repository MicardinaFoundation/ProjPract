import { defineConfig } from "umi";

export default defineConfig({
  esbuildMinifyIIFE: true,
  // layout: {
  //       title: 'Project: Nektarynki Tesco',
  //         },
  routes: [
    {
      path: "/",
      wrappers: ["@/components/ProtectedRouteSect"],
      routes: [
        { path: "/", component: "index" },
        { path: "/join", component: "join" },
        { path: "/WalletAggr", component: "WalletAggr" },
        { path: "/CompanyManager", component: "companyManager" },
        { path: "/PaymentForecast", component: "PaymentForecast" },
        { path: "/SalesForecast", component: "SalesForecast" },
        { path: "/ForecastingCircust", component: "forecastingCircust" },
      ],
    },
    { path: "/balance", component: "BalanceIndex", layout: false, title: "дв",},
    { path: "/ForecastManager", component: "forecastManager", layout: false, title: "дв",},
    {
      path: "/join",
      component: "@/pages/Special/Login/LoginPage",
      layout: false,
      title: "Вход",
    },
    // { path: "/home", component: "@/pages/HomePage/homePage", title: 'Главная страница' },
    { path: "/*", component: "@/pages/Special/404", title: "404 :с" },
  ],

  access: {},
  request: {},
  initialState: {},
  model: {},
  proxy: {
    "/api/": {
      target: "http://localhost:10280",
      changeOrigin: true,
    },
  },
  npmClient: "npm",
  mfsu: false,
});
