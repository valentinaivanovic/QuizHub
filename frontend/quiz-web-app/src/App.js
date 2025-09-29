import 'bootstrap/dist/css/bootstrap.min.css';
import { Route, Routes, Navigate, useNavigate } from 'react-router-dom';
import { useState, useEffect } from 'react';
import { jwtDecode } from "jwt-decode";

import NavigationBar from './Components/NavigationBar/NavigationBar/NavigationBar';
import Login from './Components/Authentication/Login/Login';
import Registration from './Components/Authentication/Registration/Registration';
import ProtectedRoute from './Components/ProtectedRoute/ProtectedRoute';
import QuizzesList from './Components/QuizHub/Quizzes/QuizzesList';
import SolveQuiz from './Components/QuizHub/Quizzes/SolveQuiz/SolveQuiz';
import QuizRanking from './Components/QuizHub/Quizzes/QuizRanking/QuizRanking';
import UserQuizSolutions from './Components/QuizHub/UserQuizSolutions/UserQuizSolution';
import QuizResultDetail from './Components/QuizHub/UserQuizSolutions/QuizResultDetail/QuizResultDetail';
import Categories from './Components/QuizHub/AdminComponents/Categories/Categories';
import CreateQuiz from './Components/QuizHub/AdminComponents/Quiz/CreateQuiz';
import UpdateQuiz from './Components/QuizHub/AdminComponents/Quiz/UpdateQuiz';
import AllUserResults from './Components/QuizHub/AdminComponents/AllUserResults/AllUserResults';
import GlobalRanking from './Components/QuizHub/Quizzes/GlobalRanking/GlobalRanking';

function App() {

  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);
  const navigate = useNavigate();

  useEffect(() => {
    
    const savedToken = localStorage.getItem("auth");

    if (savedToken) {
      
      try {

        const decoded = jwtDecode(savedToken);

        const currentTime = Math.floor(Date.now() / 1000);
       
        if (decoded.exp && decoded.exp < currentTime) {
          localStorage.removeItem("auth");
         
          setUser(null);
          setLoading(false);
          return;
        }

        setUser({
          token: savedToken,
          role: decoded["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"],
          username: decoded["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"]
        });

      } 
      catch (err) 
      {
        localStorage.removeItem("auth");
      }
    }
    setLoading(false);
  }, [])

  const handleLogin = (token) => {
    
    localStorage.setItem("auth", token);
    const decoded = jwtDecode(token);

    setUser({
      token: token,
      role: decoded["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"],
      username: decoded["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"]
    });

    navigate("/quizzes");
  }

  const handleLogout = () => {
    setUser(null);
    localStorage.removeItem("auth");
    navigate("/login");
  };

  return (
    <div>
      <NavigationBar user={user} handleLogout={handleLogout}/>

      <Routes>
        <Route path="/" element={user ? <Navigate to="/quizzes" /> : <Navigate to="/login" />} />
        <Route path="/registration" element={<Registration />} />
        <Route path="/login" element={<Login handleLogin={handleLogin} />} />

        <Route path="/quizzes" element={<ProtectedRoute loading={loading} user={user}>
          <QuizzesList user={user} />
        </ProtectedRoute>} />

        <Route path="/quizzes/:id/solve" element={<ProtectedRoute loading={loading} user={user}>
          <SolveQuiz />
        </ProtectedRoute>} />

        <Route path="/quizzes/:id/ranking" element={<ProtectedRoute loading={loading} user={user}>
          <QuizRanking />
        </ProtectedRoute>} />

        <Route path="/globalranking" element={<ProtectedRoute loading={loading} user={user}>
          <GlobalRanking />
        </ProtectedRoute>} />

        <Route path="/results" element={<ProtectedRoute loading={loading} user={user}>
          <UserQuizSolutions username={user?.username} />
        </ProtectedRoute>} />

        <Route path="/results/:id" element={<ProtectedRoute loading={loading} user={user}>
          <QuizResultDetail />
        </ProtectedRoute>} />

        <Route path="/categories" element={<ProtectedRoute loading={loading} user={user} requiredRole="admin">
          <Categories />
        </ProtectedRoute>} />

        <Route path="/quizzes/create" element={<ProtectedRoute loading={loading} user={user} requiredRole="admin">
          <CreateQuiz />
        </ProtectedRoute>} />

        <Route path="/quizzes/:id/update" element={<ProtectedRoute loading={loading} user={user} requiredRole="admin">
          <UpdateQuiz />
        </ProtectedRoute>} />

        <Route path="/usersresults" element={<ProtectedRoute loading={loading} user={user} requiredRole="admin">
          <AllUserResults />
        </ProtectedRoute>} />

      </Routes>
    </div>
  );
}

export default App;