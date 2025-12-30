import { useNavigate } from "react-router-dom";
import { loginFake } from "../auth";
import "../app.css";

export default function Login() {
  const navigate = useNavigate();

  function handleLogin() {
    loginFake();
    navigate("/");
  }

  return (
    <div className="page-center">
      <div className="card">
        <h2>Login</h2>
        <input placeholder="Email" />
        <input type="password" placeholder="Password" />
        <button onClick={handleLogin}>Login</button>
      </div>
    </div>
  );
}
