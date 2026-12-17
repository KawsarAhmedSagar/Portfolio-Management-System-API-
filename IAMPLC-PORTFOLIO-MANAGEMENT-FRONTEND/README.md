# Portfolio Management – Frontend

React 19 · MUI 7 · axios · react-router 7 · react-toastify. Same look and structure as `IAMPLC-USER-MANAGEMENT-FRONTEND`.

```
src/
  api/          api.js (axios + token), userApi.js (login, logout, menus, password)
  assets/       ICB logos
  components/   shared components
  contexts/     AuthContext (token + userId in sessionStorage)
  helpers/      formatDate
  layouts/      DashboardLayout (top bar, left menu from UNIT.MENU, logout, dark mode)
  pages/        LoginPage, ResetPasswordPage, Dashboard, menuPages.js
  routes/       AppRoutes, PrivateRoute
  config.js     PROJECT_ID (must match backend App:ProjectId)
```

## Run

```
npm install
npm start
```

API address: `REACT_APP_API_URL` in `.env` (see `.env.example`), default `http://localhost:5238/api/`.

## Adding a page later

1. Create `src/pages/MyPage.js`.
2. Add it to `src/pages/menuPages.js`, e.g. `"/market-price": MarketPricePage`.
3. Add a child row in `UNIT.MENU` whose `M_URL` is `market-price` (SQL script, you run it),
   then tick it for the user in User Management.
