import React, { useEffect, useState } from "react";
import { db } from "../services/firebase";
import {
  collection,
  query,
  orderBy,
  limit,
  startAfter,
  getDocs,
} from "firebase/firestore";
import PostCard from "./PostCard";

export default function PostList() {
  const [posts, setPosts] = useState([]);
  const [lastDoc, setLastDoc] = useState(null);
  const [loading, setLoading] = useState(false);
  const [done, setDone] = useState(false);

  const PAGE_SIZE = 5;

  const loadPosts = async () => {
    if (done || loading) return;
    setLoading(true);

    try {
      let q = null;

      if (!lastDoc) {
        // Primera carga
        q = query(
          collection(db, "posts"),
          orderBy("createdAt", "desc"),
          limit(PAGE_SIZE)
        );
      } else {
        // Cargar más
        q = query(
          collection(db, "posts"),
          orderBy("createdAt", "desc"),
          startAfter(lastDoc),
          limit(PAGE_SIZE)
        );
      }

      const snap = await getDocs(q);

      if (snap.empty) {
        setDone(true);
        setLoading(false);
        return;
      }

      const newPosts = snap.docs.map((doc) => ({
        id: doc.id,
        ...doc.data(),
      }));

      setPosts((prev) => {
  const merged = [...prev, ...newPosts];

  // Elimina duplicados por id
  const unique = merged.filter(
    (item, index, self) => index === self.findIndex(p => p.id === item.id)
  );

  return unique;
});


      // El último documento para la paginación
      setLastDoc(snap.docs[snap.docs.length - 1]);
    } catch (err) {
      console.error("Error loading posts:", err);
    }

    setLoading(false);
  };

  // Primera carga automáticamente
  useEffect(() => {
    loadPosts();
  }, []);

  return (
    <div style={{ marginTop: 20 }}>
      <h2>Publicaciones</h2>

      {posts.length === 0 && !loading && (
        <p>No hay publicaciones aún.</p>
      )}

      {posts.map((post) => (
       <PostCard key={post.id + "_" + post.createdAt?.seconds} post={post} />
      ))}

      {!done && (
        <button
          onClick={loadPosts}
          disabled={loading}
          style={{
            padding: "10px 14px",
            borderRadius: 8,
            background: "#1d4ed8",
            color: "#fff",
            border: "none",
            cursor: "pointer",
            marginTop: 14,
          }}
        >
          {loading ? "Cargando..." : "Cargar más"}
        </button>
      )}

      {done && (
        <p style={{ color: "#6b7280", marginTop: 10 }}>
          No hay más publicaciones.
        </p>
      )}
    </div>
  );
}

