import React, { useState } from "react";
import { db } from "../services/firebase";
import { collection, addDoc, serverTimestamp } from "firebase/firestore";
import { useAuth } from "../context/AuthContext";

export default function CreatePost() {
  const [text, setText] = useState("");
  const { user } = useAuth();

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!user) return alert("Inicia sesión para publicar.");
    const t = text.trim();
    if (!t) return;

    try {
      await addDoc(collection(db, "posts"), {
        text: t,
        user: user.email,
        createdAt: serverTimestamp(),
        likes: 0,
        likedBy: [],
      });
      setText("");
    } catch (err) {
      console.error("Error creando post:", err);
    }
  };

  return (
    <form onSubmit={handleSubmit} style={{ display: "flex", flexDirection: "column", gap: 8 }}>
      <textarea
        placeholder="¿Qué estás pensando?"
        value={text}
        onChange={(e) => setText(e.target.value)}
        style={{ padding: 10, minHeight: 80, borderRadius: 8, border: "1px solid #e5e7eb" }}
      />
      <button style={{ padding: 10, borderRadius: 8, background: "#111827", color: "#fff", border: "none", cursor: "pointer" }}>
        Publicar
      </button>
    </form>
  );
}
