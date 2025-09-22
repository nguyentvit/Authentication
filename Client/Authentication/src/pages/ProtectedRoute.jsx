import { useContext } from "react";
import config from "../config";
import { Navigate } from "react-router-dom";
import { UserContext } from "../contexts/UserContext";

export default function ProtectedRoute({ children, allowedRoles }) {
  const { user } = useContext(UserContext);
  const role = localStorage.getItem("role");
  console.log(role);
  if (!user) {
    return <Navigate to={config.routes.login} replace />;
  }

  if (!allowedRoles.includes(role)) {
    return <Navigate to={config.routes.unauthorized} replace />;
  }

  return children;
}
