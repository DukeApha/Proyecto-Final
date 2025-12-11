import { useAuth } from "../context/AuthContext";
import CreatePost from "../components/CreatePost";
import PostList from "../components/PostList";

// 🎨 Estilos modernos
const styles = {
  container: {
    minHeight: "100vh",
    display: "flex",
    justifyContent: "center",
    alignItems: "flex-start",
    background: "linear-gradient(135deg, #eef2ff, #e0e7ff, #f5f3ff)",
    padding: "40px 20px",
  },

  card: {
    background: "rgba(255, 255, 255, 0.85)",
    backdropFilter: "blur(12px)",
    padding: "35px",
    width: "100%",
    maxWidth: "650px",
    borderRadius: "18px",
    boxShadow: "0 8px 25px rgba(0, 0, 0, 0.15)",
    border: "1px solid rgba(255, 255, 255, 0.4)",
  },

  h1: {
    fontSize: "28px",
    fontWeight: "700",
    color: "#1e293b",
    marginBottom: "5px",
  },

  p: {
    fontSize: "16px",
    color: "#475569",
  },

  button: {
    marginTop: "25px",
    padding: "14px",
    background: "#ef4444",
    color: "white",
    border: "none",
    cursor: "pointer",
    borderRadius: "10px",
    width: "100%",
    fontSize: "17px",
    fontWeight: "600",
    transition: "0.2s",
  },

  link: {
    color: "#2563eb",
    fontWeight: "600",
    textDecoration: "none",
    display: "block",
    marginTop: "10px",
    fontSize: "15px",
  },
};

function Home() {
  const { user, logout } = useAuth();

  return (
    <div style={styles.container}>
      <div style={styles.card}>

        <h1 style={styles.h1}>Muro Interactivo</h1>

        {user ? (
          <>
            <p style={styles.p}>
              Bienvenido, <strong>{user.email}</strong>
            </p>

            {/* Crear publicación */}
            <CreatePost />

            {/* Lista de publicaciones */}
            <PostList />

            {/* Cerrar sesión */}
            <button style={styles.button} onClick={logout}>
              Cerrar sesión
            </button>

            <a href="/profile" style={styles.link}>Mi Perfil</a>
          </>
        ) : (
          <>
            <p style={styles.p}>Debes iniciar sesión para ver y publicar.</p>
            <a href="/login" style={styles.link}>Iniciar sesión</a>
            <a href="/register" style={styles.link}>Crear cuenta</a>
          </>
        )}
      </div>
    </div>
  );
}

export default Home;

