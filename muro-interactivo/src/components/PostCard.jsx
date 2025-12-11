import React, { useEffect, useState } from "react";
import { useAuth } from "../context/AuthContext";
import {
  doc,
  deleteDoc,
  updateDoc,
  arrayUnion,
  arrayRemove,
  collection,
  addDoc,
  query,
  orderBy,
  onSnapshot,
  serverTimestamp,
} from "firebase/firestore";
import { db } from "../services/firebase";

// Helper: convierte timestamp de Firestore a "hace X"
function timeAgo(ts) {
  if (!ts) return "";
  const now = Date.now();
  const t = ts.seconds ? ts.seconds * 1000 : new Date(ts).getTime();
  const diff = Math.floor((now - t) / 1000); // segundos

  if (diff < 60) return `${diff}s`;
  if (diff < 3600) return `${Math.floor(diff / 60)}m`;
  if (diff < 86400) return `${Math.floor(diff / 3600)}h`;
  if (diff < 2592000) return `${Math.floor(diff / 86400)}d`;
  return new Date(t).toLocaleDateString();
}

// Genera color determinístico por texto (email/username)
function colorFromString(str) {
  let hash = 0;
  for (let i = 0; i < str.length; i++) hash = str.charCodeAt(i) + ((hash << 5) - hash);
  const c = (hash & 0x00ffffff).toString(16).toUpperCase();
  return "#" + "00000".substring(0, 6 - c.length) + c;
}

export default function PostCard({ post }) {
  const { user } = useAuth();
  const [likes, setLikes] = useState(post.likes || 0);
  const [likedBy, setLikedBy] = useState(post.likedBy || []);
  const [comments, setComments] = useState([]);
  const [commentText, setCommentText] = useState("");

  useEffect(() => {
    setLikes(post.likes || 0);
    setLikedBy(post.likedBy || []);
  }, [post]);

  // Listen comments subcollection
  useEffect(() => {
    const q = query(collection(db, "posts", post.id, "comments"), orderBy("createdAt", "asc"));
    const unsub = onSnapshot(q, (snap) => {
      const arr = snap.docs.map((d) => ({ id: d.id, ...d.data() }));
      setComments(arr);
    });
    return () => unsub();
  }, [post.id]);

  const handleDelete = async () => {
    if (!user || user.email !== post.user) return alert("No puedes borrar este post.");
    if (!window.confirm("¿Eliminar publicación?")) return;
    try {
      await deleteDoc(doc(db, "posts", post.id));
    } catch (err) {
      console.error("Error deleting post:", err);
    }
  };

  const handleLike = async () => {
    if (!user) return alert("Inicia sesión para dar like.");
    const pRef = doc(db, "posts", post.id);
    const already = likedBy.includes(user.email);
    try {
      if (!already) {
        await updateDoc(pRef, {
          likes: (likes || 0) + 1,
          likedBy: arrayUnion(user.email),
        });
        setLikes((s) => s + 1);
        setLikedBy((arr) => [...arr, user.email]);
      } else {
        await updateDoc(pRef, {
          likes: (likes || 1) - 1,
          likedBy: arrayRemove(user.email),
        });
        setLikes((s) => Math.max(0, s - 1));
        setLikedBy((arr) => arr.filter((e) => e !== user.email));
      }
    } catch (err) {
      console.error("Error updating like:", err);
    }
  };

  const handleAddComment = async (e) => {
    e.preventDefault();
    if (!user) return alert("Inicia sesión para comentar.");
    const text = commentText.trim();
    if (!text) return;
    try {
      await addDoc(collection(db, "posts", post.id, "comments"), {
        text,
        user: user.email,
        createdAt: serverTimestamp(),
      });
      setCommentText("");
    } catch (err) {
      console.error("Error posting comment:", err);
    }
  };

  // Avatar: iniciales + color
  const avatarText = (post.user || "U").split("@")[0].slice(0,2).toUpperCase();
  const avatarColor = colorFromString(post.user || "user");

  return (
    <div style={styles.card}>
      <div style={styles.header}>
        <div style={{...styles.avatar, background: avatarColor}}>{avatarText}</div>
        <div style={styles.meta}>
          <strong>{post.user}</strong>
          <div style={styles.time}>{timeAgo(post.createdAt)}</div>
        </div>
        {user && user.email === post.user && (
          <button style={styles.deleteBtn} onClick={handleDelete}>Eliminar</button>
        )}
      </div>

      <div style={styles.content}>
        <p style={{whiteSpace: 'pre-wrap'}}>{post.text}</p>
      </div>

      <div style={styles.actions}>
        <button style={styles.likeBtn} onClick={handleLike}>
          {likedBy.includes(user?.email) ? "💙" : "🤍"} {likes || 0}
        </button>
        <div style={styles.flexSpacer} />
        <div style={styles.commentCount}>{comments.length} comentarios</div>
      </div>

      <div style={styles.comments}>
        {comments.map(c => (
          <div key={c.id} style={styles.comment}>
            <small style={styles.commentUser}>{c.user}</small>
            <span style={styles.commentText}>{c.text}</span>
          </div>
        ))}

        <form onSubmit={handleAddComment} style={styles.commentForm}>
          <input
            placeholder="Escribe un comentario..."
            value={commentText}
            onChange={(e) => setCommentText(e.target.value)}
            style={styles.commentInput}
          />
          <button style={styles.commentBtn} type="submit">Enviar</button>
        </form>
      </div>
    </div>
  );
}

const styles = {
  card: {
    padding: 14,
    marginBottom: 14,
    background: "#fff",
    borderRadius: 10,
    boxShadow: "0 2px 8px rgba(0,0,0,0.06)",
  },
  header: {
    display: "flex",
    alignItems: "center",
    gap: 12,
    marginBottom: 8,
  },
  avatar: {
    width: 44,
    height: 44,
    borderRadius: "50%",
    display: "flex",
    alignItems: "center",
    justifyContent: "center",
    color: "#fff",
    fontWeight: "700",
  },
  meta: {
    display: "flex",
    flexDirection: "column",
    fontSize: 14,
  },
  time: {
    fontSize: 12,
    color: "#6b7280",
  },
  deleteBtn: {
    marginLeft: "auto",
    background: "#ef4444",
    color: "#fff",
    border: "none",
    padding: "6px 10px",
    borderRadius: 6,
    cursor: "pointer",
    fontSize: 12,
  },
  content: {
    marginTop: 6,
    marginBottom: 10,
    fontSize: 15,
    color: "#111827",
  },
  actions: {
    display: "flex",
    alignItems: "center",
    gap: 8,
    marginBottom: 10,
  },
  likeBtn: {
    border: "none",
    background: "transparent",
    cursor: "pointer",
    fontSize: 16,
  },
  flexSpacer: { flex: 1 },
  commentCount: { fontSize: 13, color: "#6b7280" },

  comments: {
    marginTop: 10,
  },
  comment: {
    padding: "6px 8px",
    borderRadius: 6,
    background: "#f3f4f6",
    marginBottom: 8,
  },
  commentUser: {
    display: "block",
    fontSize: 12,
    color: "#374151",
    marginBottom: 4,
    fontWeight: 700,
  },
  commentText: { fontSize: 14, color: "#111827" },
  commentForm: { display: "flex", gap: 8, marginTop: 6 },
  commentInput: {
    flex: 1,
    padding: "8px 10px",
    borderRadius: 6,
    border: "1px solid #e5e7eb",
  },
  commentBtn: {
    padding: "8px 10px",
    borderRadius: 6,
    border: "none",
    background: "#2563eb",
    color: "#fff",
    cursor: "pointer",
  },
};
