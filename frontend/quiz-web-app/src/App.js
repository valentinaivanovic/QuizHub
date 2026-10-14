import 'bootstrap/dist/css/bootstrap.min.css';
import { Route, Routes, Navigate, useNavigate } from 'react-router-dom';
import { lazy, Suspense } from 'react';
import { useSelector, useDispatch } from 'react-redux';
import { logout } from './Store/authSlice'; 

import NavigationBar from './Components/NavigationBar/NavigationBar/NavigationBar';
import Login from './Components/Authentication/Login/Login';
import Registration from './Components/Authentication/Registration/Registration';
import ProtectedRoute from './Components/ProtectedRoute/ProtectedRoute';


const QuizzesList = lazy(() => import('./Components/QuizHub/Quizzes/QuizzesList'));
const SolveQuiz = lazy(() => import('./Components/QuizHub/Quizzes/SolveQuiz/SolveQuiz'));
const QuizRanking = lazy(() => import('./Components/QuizHub/Quizzes/QuizRanking/QuizRanking'));
const UserQuizSolutions = lazy(() => import('./Components/QuizHub/UserQuizSolutions/UserQuizSolution'));
const QuizResultDetail = lazy(() => import('./Components/QuizHub/UserQuizSolutions/QuizResultDetail/QuizResultDetail'));
const Categories = lazy(() => import('./Components/QuizHub/AdminComponents/Categories/Categories'));
const CreateQuiz = lazy(() => import('./Components/QuizHub/AdminComponents/Quiz/CreateQuiz'));
const UpdateQuiz = lazy(() => import('./Components/QuizHub/AdminComponents/Quiz/UpdateQuiz'));
const AllUserResults = lazy(() => import('./Components/QuizHub/AdminComponents/AllUserResults/AllUserResults'));
const GlobalRanking = lazy(() => import('./Components/QuizHub/Quizzes/GlobalRanking/GlobalRanking'));

function App() {
  // Uzimamo ulogovanog korisnika direktno iz Redux-a
  const { user } = useSelector((state) => state.auth);
  const dispatch = useDispatch();
  const navigate = useNavigate();

  // Token i provera ekspiracije se sada automatski rade unutar authSlice-a, 

  const handleLogout = () => {
    dispatch(logout()); // Pozivamo Redux akciju za odjavu
    navigate("/login");
  };

  return (
    <div>
      <NavigationBar user={user} handleLogout={handleLogout}/>

      <Suspense fallback={<div className="text-center mt-5">Učitavanje stranice...</div>}>
        <Routes>
          <Route path="/" element={user ? <Navigate to="/quizzes" /> : <Navigate to="/login" />} />
          <Route path="/registration" element={<Registration />} />
          <Route path="/login" element={<Login />} />

          <Route path="/quizzes" element={<ProtectedRoute user={user}>
            <QuizzesList user={user} />
          </ProtectedRoute>} />

          <Route path="/quizzes/:id/solve" element={<ProtectedRoute user={user}>
            <SolveQuiz />
          </ProtectedRoute>} />

          <Route path="/quizzes/:id/ranking" element={<ProtectedRoute user={user}>
            <QuizRanking />
          </ProtectedRoute>} />

          <Route path="/globalranking" element={<ProtectedRoute user={user}>
            <GlobalRanking />
          </ProtectedRoute>} />

          <Route path="/results" element={<ProtectedRoute user={user}>
            <UserQuizSolutions username={user?.username} />
          </ProtectedRoute>} />

          <Route path="/results/:id" element={<ProtectedRoute user={user}>
            <QuizResultDetail />
          </ProtectedRoute>} />

          <Route path="/categories" element={<ProtectedRoute user={user} requiredRole="admin">
            <Categories />
          </ProtectedRoute>} />

          <Route path="/quizzes/create" element={<ProtectedRoute user={user} requiredRole="admin">
            <CreateQuiz />
          </ProtectedRoute>} />

          <Route path="/quizzes/:id/update" element={<ProtectedRoute user={user} requiredRole="admin">
            <UpdateQuiz />
          </ProtectedRoute>} />

          <Route path="/usersresults" element={<ProtectedRoute user={user} requiredRole="admin">
            <AllUserResults />
          </ProtectedRoute>} />

        </Routes>
      </Suspense>
    </div>
  );
}

export default App;