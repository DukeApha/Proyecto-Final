import { initializeApp } from "firebase/app";
import { getAuth } from "firebase/auth";
import { getFirestore } from "firebase/firestore";

const firebaseConfig = {
  apiKey: "AIzaSyANiaQdPRTFK5qCg9Gf3laB6jZyAkTYbg8",
  authDomain: "muro-interactivo-c1060.firebaseapp.com",
  projectId: "muro-interactivo-c1060",
  messagingSenderId: "499455644578",
  appId: "1:499455644578:web:f0e3fc1d817569df92d8fb",
  measurementId: "G-ES0BKTG7PC"
};

const app = initializeApp(firebaseConfig);

export const auth = getAuth(app);
export const db = getFirestore(app);

