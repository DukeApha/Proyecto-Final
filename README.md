# 📌 Muro Interactivo

Aplicación web desarrollada con **React + Firebase**, que permite a los usuarios:

- Crear una cuenta e iniciar sesión.
- Publicar mensajes.
- Ver publicaciones de otros usuarios.
- Dar likes en tiempo real.
- Comentar publicaciones.
- Eliminar publicaciones propias.
- Ver el perfil con sus publicaciones.
- Cargar publicaciones por paginación (“Cargar más”).

El proyecto implementa un diseño moderno con estilo **Glass UI**, optimizado para usabilidad.

---

## 🚀 Tecnologías utilizadas

- **React + Vite**
- **Firebase Authentication**
- **Firebase Firestore**
- **CSS + Estilos inline modernos**
- **React Router DOM**

---

## 📂 Estructura del proyecto

src/
│── components/
│ ├── CreatePost.jsx
│ ├── PostList.jsx
│ └── PostCard.jsx
│
│── context/
│ └── AuthContext.jsx
│
│── pages/
│ ├── Home.jsx
│ ├── Login.jsx
│ ├── Register.jsx
│ └── Profile.jsx
│
│── services/
│ └── firebase.js
│
│── styles/ (opcional)
│
│── App.jsx
│── main.jsx


---


🔐 Funciones principales
✔ Registro e inicio de sesión

Usando Firebase Authentication.

✔ Sistema de publicaciones

Cada usuario puede crear, listar y eliminar sus publicaciones.

✔ Comentarios

Cada post puede recibir comentarios de cualquier usuario autenticado.

✔ Likes en tiempo real

Firestore actualiza los likes sin refrescar la pantalla.

✔ Paginación (“Cargar más”)

Las publicaciones no cargan todas de golpe, solo 5 por página.

✔ Perfil del usuario

Muestra sus datos y todas sus publicaciones ordenadas por fecha.

🎨 Diseño moderno

La app utiliza un estilo:

Glass UI (tarjetas con blur)

Gradiente moderno en el fondo

Tipografía limpia

Sombra y bordes suaves

UI responsiva




### 🏠 Inicio
![Inicio](home.png)

### 👤 Perfil
![Perfil](perfil.png)


### 👤 Crear Cuenta
![Register](register.png)

### 👤 Muro Interactivo
![Muro Interactivo](Muro.png)


📄 Licencia

Proyecto de uso educativo.
Puedes modificarlo libremente para tus tareas o proyectos personales.


👤 Autor

Luis Manuel Adames
Ingeniero de Software
Proyecto desarrollado como práctica de desarrollo web usando Firebase.


