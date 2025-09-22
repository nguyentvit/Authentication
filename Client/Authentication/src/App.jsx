import { BrowserRouter as Router, Routes, Route } from "react-router-dom";
import { publicRoutes, privateRoutes } from "./router";
import DefaultLayout from "./components/Layout/DefaultLayout";
import { UserProvider } from "./contexts/UserContext";
import { ToastContainer } from "react-toastify";
import ProtectedRoute from "./pages/ProtectedRoute";
import NotFound from "./pages/NotFound";
import React from "react";

function App() {
  return (
    <UserProvider>
      <Router>
        <div className="App">
          <Routes>
            {publicRoutes.map((route, index) => {
              const Page = route.component;
              return <Route key={index} path={route.path} element={<Page />} />;
            })}
            {privateRoutes.map((route, index) => {
              const Layout = route.layout || DefaultLayout;
              const Page = route.component;
              return (
                <Route
                  key={index}
                  path={route.path}
                  element={
                    <Layout>
                      <ProtectedRoute allowedRoles={route.allowedRoles}>
                        <Page />
                      </ProtectedRoute>
                    </Layout>
                  }
                />
              );
            })}
            <Route path="*" element={<NotFound />} />
          </Routes>
          <ToastContainer
            position="top-right"
            style={{ width: "340px", textAlign: "left" }}
            autoClose={3000}
          />
        </div>
      </Router>
    </UserProvider>
  );
}

export default App;
