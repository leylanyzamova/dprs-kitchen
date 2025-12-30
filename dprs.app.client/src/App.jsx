import { BrowserRouter, Routes, Route } from "react-router-dom";
import Home from "./pages/Home";
import Login from "./pages/Login";
import Register from "./pages/Register";
import AppNavbar from "./components/Navbar";
import RecipeDetail from "./pages/RecipeDetail";

import "./app.css";

export default function App() {
  return (
    <BrowserRouter>
      <AppNavbar />
      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="/login" element={<Login />} />
        <Route path="/register" element={<Register />} />
<Route path="/recipes/:id" element={<RecipeDetail />} />

      </Routes>
    </BrowserRouter>
  );
}
