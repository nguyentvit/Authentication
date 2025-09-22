import config from "../config"
import { validRole } from "../config/routes";
import Login from "../modules/auth/Login";
import HomeRedirect from "../pages/HomeRedirect";
import AdminDashboard from "../pages/AdminDashboard";
import UserDashboard from "../pages/UserDashboard";
import Register from "../modules/auth/Register";

const publicRoutes = [
  { path: config.routes.login, component: Login, layout: null },
  { path: config.routes.home, component: HomeRedirect, layout: null },
  {path: config.routes.register, component: Register, layout: null}
];

const privateRoutes = [
    {
        path: config.routes.adminDashboard,
        component: AdminDashboard,
        allowedRoles: [validRole.admin]
    },
    {
        path: config.routes.userDashboard,
        component: UserDashboard,
        allowedRoles: [validRole.user]
    }
];

export { publicRoutes, privateRoutes };