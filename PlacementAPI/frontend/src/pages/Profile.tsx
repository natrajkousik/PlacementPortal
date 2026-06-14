import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import api from "../services/api";

export default function Profile() {
  const [user, setUser] = useState<any>(null);
  const [sub, setSub] = useState<any>(null);
  const navigate = useNavigate();

  useEffect(() => {
    api.get("/auth/me").then((res) => setUser(res.data)).catch(() => setUser(null));
    api.get("/subscription/status").then((res) => setSub(res.data)).catch(() => setSub(null));
  }, []);

  if (!user) return <div style={{ padding: 20 }}>Loading...</div>;

  return (
    <div style={{ padding: 20 }}>
      <h2>Profile</h2>
      <p>Name: {user.name}</p>
      <p>Email: {user.email}</p>
      <p>Premium: {sub && sub.isPaid ? "Yes" : "No"}</p>
      {sub && (
        <div>
          <p>Ends: {sub.subscriptionEnd ? new Date(sub.subscriptionEnd).toLocaleString() : "-"}</p>
        </div>
      )}

      <div style={{ marginTop: 12 }}>
        <button onClick={() => navigate("/subscription")}>Manage Subscription</button>
        <button
          onClick={() => {
            localStorage.removeItem("token");
            navigate("/login");
          }}
          style={{ marginLeft: 8 }}
        >
          Logout
        </button>
      </div>
    </div>
  );
}
