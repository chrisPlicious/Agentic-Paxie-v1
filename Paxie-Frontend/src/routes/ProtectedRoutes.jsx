import { Navigate } from "react-router-dom";

export const isLoggedIn = () => {
  return !!localStorage.getItem("authToken");
};

export const isUserLoggedIn = () => {
  return !!localStorage.getItem("npax-userid");
};

const ProtectedRoute = ({ children }) => {
  if (!isLoggedIn()) {
    return <Navigate to="/admin/login" replace />;
  }

  return children;
};

export const UserProtectedRoute = ({ children }) => {
  if (!isUserLoggedIn()) {
    return <Navigate to="/" replace />;
  }

  return children;
};

export default ProtectedRoute;
