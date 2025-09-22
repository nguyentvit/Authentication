import { Navigate } from "react-router-dom";
import config from "../config";
import { validRole } from "../config/routes";
import { useContext } from "react";
import { UserContext } from "../contexts/UserContext";
import React from "react";
function HomeRedirect() {
  const { user } = useContext(UserContext);
  const role = localStorage.getItem("role");

  if (!user) {
    return <Navigate to={config.routes.login} replace />;
  }

  switch (role) {
    case validRole.user:
      return <Navigate to={config.routes.userDashboard} replace />;
    case validRole.admin:
      return <Navigate to={config.routes.adminDashboard} replace />;
    default:
      return <Navigate to="/unauthorized" replace />;
  }
}

export default HomeRedirect;
