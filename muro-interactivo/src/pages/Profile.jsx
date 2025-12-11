import React, { useEffect, useState } from "react";
import { useAuth } from "../context/AuthContext";
import { db } from "../services/firebase";
import { collection, query, where, onSnapshot, orderBy } from "firebase/firestore";
import PostCard from "../components/PostCard";

function colorFromString(str) {
  let hash = 0;
  for (let i = 0; i < str.length; i++) hash = str.charCodeAt(i) + ((hash << 5) - hash);
  const c = (hash & 0x00ffffff).toString(16).toUpperCase();
  return "#" + "00000".substring(0, 6 - c.length) + c;
}

export default function Profile() {
  const { user, logout } = useAuth();
  const [posts, setPosts] = useState([]);

  useEffect(() => {
    if (!user) return;

    const q = query(
      collection(db, "posts"),
      where("user", "==", user.email),
      orderBy("createdAt", "desc")
    );

    const unsub = onSnapshot(q, (snap) => {
      const arr = snap.docs.map(d => ({ id: d.id, ...d.data() }));
      setPosts(arr);
    });
    return () => unsub();
  }, [user]);

  if (!user) return <p>Inicia sesión para ver tu perfil.</p>;

  const avatarText = user.email.split("@")[0].slice(0,2).toUpperCase();
  const avatarColor = colorFromString(user.email);

  return (
    <div style={styles.container}>
      <div style={styles.card}>
        <div style={styles.header}>
          <div style={{ ...styles.avatar, background: avatarColor }}>{avatarText}</div>
          <div>
            <h2 style={{ margin: 0 }}>{user.email}</h2>
            <p style={{ color: "#6b7280", margin: 0 }}>{posts.length} publicaciones</p>
          </div>
        </div>

        <button style={styles.logout} onClick={logout}>
          Cerrar sesión
        </button>

        <h3 style={{ marginTop: 30 }}>Mis publicaciones</h3>

        {posts.length === 0 && <p>No has publicado nada todavía.</p>}

        {posts.map(p => (
          <PostCard key={p.id} post={p} />
        ))}
      </div>
    </div>
  );
}

const styles = {
  container: {
    padding: 20,
    display: "flex",
    justifyContent: "center",
  },
  card: {
    width: "100%",
    maxWidth: 600,
  },
  header: {
    display: "flex",
    alignItems: "center",
    gap: 14,
  },
  avatar: {
    width: 60,
    height: 60,
    borderRadius: "50%",
    display: "flex",
    alignItems: "center",
    justifyContent: "center",
    color: "#fff",
    fontSize: 22,
    fontWeight: "700",
  },
  logout: {
    marginTop: 14,
    padding: "10px 14px",
    border: "none",
    background: "#dc2626",
    color: "#fff",
    borderRadius: 8,
    cursor: "pointer",
  },
};
