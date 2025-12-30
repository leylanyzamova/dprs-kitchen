import { Link } from "react-router-dom";
import { isLoggedIn, logout } from "../auth";

export default function AppNavbar() {
    const loggedIn = isLoggedIn();

    return (
        <header style={{
            background: "#fff",
            borderBottom: "1px solid #eee",
            padding: "16px 32px",
            display: "flex",
            justifyContent: "space-between",
            alignItems: "center"
        }}>
            <Link
                to="/"
                style={{
                    textDecoration: "none",
                    fontSize: 22,
                    fontWeight: 700,
                    color: "#e63946"
                }}
            >
                🍽️ DPRS Kitchen
            </Link>

            <nav style={{ display: "flex", gap: 20 }}>
                <Link to="/" style={linkStyle}>Home</Link>

                {!loggedIn && (
                    <>
                        <Link to="/login" style={linkStyle}>Login</Link>
                        <Link to="/register" style={linkStyle}>Register</Link>
                    </>
                )}

                {loggedIn && (
                    <button onClick={logout} style={logoutBtn}>
                        Logout
                    </button>
                )}
            </nav>
        </header>
    );
}

const linkStyle = {
    textDecoration: "none",
    color: "#333",
    fontWeight: 500
};

const logoutBtn = {
    background: "#e63946",
    color: "#fff",
    border: "none",
    padding: "6px 14px",
    borderRadius: 6,
    cursor: "pointer"
};
