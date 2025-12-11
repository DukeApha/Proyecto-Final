import { Outlet } from "react-router-dom";

function MainLayout() {
  return (
    <div style={styles.wrapper}>
      <div style={styles.container}>
        <Outlet />
      </div>
    </div>
  );
}

const styles = {
  wrapper: {
    width: "100%",
    minHeight: "100vh",
    backgroundColor: "#F3F4F6", // gris claro
    display: "flex",
    justifyContent: "center",
    alignItems: "center",
  },
  container: {
    width: "100%",
    maxWidth: "900px",
    background: "#FFFFFF",
    padding: "40px",
    borderRadius: "12px",
    boxShadow: "0px 6px 20px rgba(0,0,0,0.1)",
  },
};

export default MainLayout;


