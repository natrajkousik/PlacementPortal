import { BrowserRouter, Routes, Route, Link } from "react-router-dom";
import Login from "./pages/Login";
import Register from "./pages/Register";
import Home from "./pages/Home";
import Profile from "./pages/Profile";
import Experiences from "./pages/Experiences";
import ExperienceDetail from "./pages/ExperienceDetail";
import Subscription from "./pages/Subscription";
import Resources from "./pages/Resources";
import ResourceDetail from "./pages/ResourceDetail";
import Guidelines from "./pages/Guidelines";
import GuidelineDetail from "./pages/GuidelineDetail";
import ProtectedRoute from "./components/ProtectedRoute";
import "./App.css";

function App() {
  return (
    <BrowserRouter>
      <nav style={{ padding: 12 }}>
        <Link to="/">Home</Link> | <Link to="/experiences">Experiences</Link> | <Link to="/resources">Resources</Link> | <Link to="/guidelines">Guidelines</Link> | <Link to="/profile">Profile</Link> | <Link to="/subscription">Subscribe</Link> | <Link to="/login">Login</Link> | <Link to="/register">Register</Link>
      </nav>
      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="/login" element={<Login />} />
        <Route path="/register" element={<Register />} />
        <Route path="/profile" element={<ProtectedRoute><Profile /></ProtectedRoute>} />
        <Route path="/experiences" element={<Experiences/>} />
        <Route path="/experiences/:id" element={<ExperienceDetail/>} />
        <Route path="/resources" element={<Resources/>} />
        <Route path="/resources/:id" element={<ResourceDetail/>} />
        <Route path="/guidelines" element={<Guidelines/>} />
        <Route path="/guidelines/:id" element={<GuidelineDetail/>} />
        <Route path="/subscription" element={<ProtectedRoute><Subscription/></ProtectedRoute>} />
      </Routes>
    </BrowserRouter>
  );
}

export default App;
