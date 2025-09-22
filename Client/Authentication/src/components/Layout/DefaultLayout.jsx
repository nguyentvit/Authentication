import PropTypes from "prop-types";
import { UserContext } from "../../contexts/UserContext";
import { useContext } from "react";
import { useNavigate } from "react-router-dom";
function DefaultLayout({ children }) {
  const navigate = useNavigate();
  const { user, logout } = useContext(UserContext);
  const handleLogout = async () => {
    await logout();
    navigate("/login");
  };
  return (
  <>
    <div className="flex bg-gray-100 min-h-screen">
      {children}
    </div>

    {user && (
      <div className="fixed inset-0 flex justify-center items-center bg-transparent z-50">
        <button
          onClick={handleLogout}
          className="px-6 py-3 bg-red-500 text-white rounded-lg shadow-lg hover:bg-red-600 transition"
        >
          Logout
        </button>
      </div>
    )}
  </>
);

}
DefaultLayout.propTypes = {
  children: PropTypes.node.isRequired,
};
export default DefaultLayout;
