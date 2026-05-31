import { Routes, Route } from 'react-router-dom';
import LandingPage from './components/LandingPage';
import AboutUs from './components/About Us';
import Career from './components/Career';
import Login from './components/admin/Login';
import Home from './components/admin/Home';
import ProtectedRoute, { UserProtectedRoute } from './routes/ProtectedRoutes';
import NotFound from './components/NotFound';
import ProductsandServices from './components/ProductsandServices';
import WebPageLogin from './components/WebPageLogin';
import ChatbotPlugin from './components/ChatbotPlugin';

export default function App() {
  return (
      <Routes>
        <Route path="/" element={<WebPageLogin />} />
        <Route path="/LandingPage" element={<UserProtectedRoute><LandingPage /></UserProtectedRoute>} />
        <Route path="/AboutUs" element={<UserProtectedRoute><AboutUs /></UserProtectedRoute>} />
        <Route path="/ProductsandServices" element={<UserProtectedRoute><ProductsandServices /></UserProtectedRoute>} />
        <Route path="/Career" element={<UserProtectedRoute><Career /></UserProtectedRoute>} />
        <Route path="/plugin" element={<ChatbotPlugin />} />

        <Route path="/admin/login" element={<Login />} />
        <Route path="/admin/home" element={<ProtectedRoute><Home /></ProtectedRoute>} />
        <Route path="*" element={<NotFound />} />
      </Routes>
   
  );
}