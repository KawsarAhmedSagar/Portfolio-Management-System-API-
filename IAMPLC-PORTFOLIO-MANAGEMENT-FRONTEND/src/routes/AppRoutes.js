import React from "react";
import { Routes, Route } from "react-router-dom";
import PrivateRoute from "./PrivateRoute";
import LoginPage from "../pages/LoginPage";
import ResetPasswordPage from "../pages/ResetPasswordPage";
import menuPages from "../pages/menuPages";
import NotMigratedPage from "../pages/NotMigratedPage";
import DashboardLayout from "../layouts/DashboardLayout";

const AppRoutes = () => {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />
      <Route path="/reset-password" element={<ResetPasswordPage />} />

      {/* All menu pages are shown inside DashboardLayout (PrivateRoute sends guests to /login) */}
      <Route
        path="/"
        element={
          <PrivateRoute>
            <DashboardLayout />
          </PrivateRoute>
        }
      >
        {/* Default dashboard */}
        <Route index element={React.createElement(menuPages["/dashboard"])} />

        {/* Pages from UNIT.MENU.M_URL (must match a key in menuPages.js) */}
        {Object.entries(menuPages)
          .filter(([path]) => path !== "/dashboard")
          .map(([path, Component]) => (
            <Route key={path} path={path.replace(/^\//, "")} element={<Component />} />
          ))}

        {/* Permitted menu whose page is not built yet */}
        <Route path="*" element={<NotMigratedPage />} />
      </Route>
    </Routes>
  );
};

export default AppRoutes;
