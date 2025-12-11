import { useState } from "react";
import { useAuth } from "../context/AuthContext";
import { useNavigate, Link } from "react-router-dom";

function Login() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const { login } = useAuth();
  const navigate = useNavigate();

  const handleLogin = async (e) => {
    e.preventDefault();
    try {
      await login(email, password);
      navigate("/");
    } catch (error) {
      alert("Error al iniciar sesión: " + error.message);
    }
  };

  return (
    <div style={styles.container}>
      <div style={styles.card}>
        <h2 style={styles.title}>Iniciar Sesión</h2>

        <form onSubmit={handleLogin} style={styles.form}>
          <input
            type="email"
            placeholder="Correo electrónico"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            style={styles.input}
          />

          <input
            type="password"
            placeholder="Contraseña"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            style={styles.input}
          />

          <button type="submit" style={styles.button}>
            Entrar
          </button>
        </form>

        <p style={{ marginTop: "12px" }}>
          ¿No tienes cuenta?{" "}
          <Link to="/register" style={styles.link}>
            Registrarse
          </Link>
        </p>
      </div>
    </div>
  );
}

const styles = {
  container: {
    height: "100vh",
    display: "flex",
    justifyContent: "center",
    alignItems: "center",
    background: "#e8f5e9", // Verde suave
  },
  card: {
    background: "white",
    padding: "35px",
    borderRadius: "10px",
    width: "350px",
    textAlign: "center",
    boxShadow: "0px 6px 18px rgba(0,0,0,0.15)",
  },
  title: {
    marginBottom: "15px",
    fontSize: "24px",
    color: "#1b5e20",
    fontWeight: "600",
  },
  form: {
    display: "flex",
    flexDirection: "column",
    gap: "15px",
  },
  input: {
    padding: "12px",
    borderRadius: "6px",
    border: "1px solid #bdbdbd",
    fontSize: "15px",
  },
  button: {
    padding: "12px",
    background: "#2e7d32",
    color: "white",
    border: "none",
    cursor: "pointer",
    borderRadius: "6px",
    fontWeight: "600",
    fontSize: "15px",
    transition: "0.2s",
  },
  link: {
    color: "#2e7d32",
    fontWeight: "bold",
    textDecoration: "none",
  },
};

fontFamily: "Inter, sans-serif"

export default Login;





