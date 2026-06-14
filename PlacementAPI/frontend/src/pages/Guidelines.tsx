import { useEffect, useState } from "react";
import api from "../services/api";
import { Link, useNavigate } from "react-router-dom";

export default function Guidelines() {
  const [items, setItems] = useState<any[]>([]);
  const navigate = useNavigate();

  useEffect(() => {
    api.get("/guidelines").then((res) => setItems(res.data)).catch((err) => {
      if (err.response && err.response.status === 403) navigate('/subscription');
      else setItems([]);
    });
  }, []);

  return (
    <div style={{ padding: 20 }}>
      <h2>Guidelines</h2>
      {items.length === 0 && <p>No guidelines yet.</p>}
      <ul>
        {items.map((it) => (
          <li key={it.id}>
            <Link to={`/guidelines/${it.id}`}>{it.title} {it.isPremium ? '(Premium)' : ''}</Link>
          </li>
        ))}
      </ul>
    </div>
  );
}
