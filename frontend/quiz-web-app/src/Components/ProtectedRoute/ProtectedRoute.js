import { Navigate } from "react-router-dom";

const ProtectedRoute = ({ user, loading, requiredRole, children }) => {
  if (loading) return null;

  if (!user) {
    return <Navigate to="/login" replace />;
  }

  if (requiredRole && user.role !== requiredRole) {
    return <Navigate to="/quizzes" replace />; 
  }

  return children;
};

export default ProtectedRoute;