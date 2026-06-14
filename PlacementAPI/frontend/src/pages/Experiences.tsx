import { useEffect, useState } from "react";
import api from "../services/api";
import { Link } from "react-router-dom";

export default function Experiences() {
  const [items, setItems] = useState<any[]>([]);

  useEffect(() => {
    api.get("/interview-experiences").then((res) => setItems(res.data)).catch(() => setItems([]));
  }, []);

  return (
    <div style={{ padding: 20 }}>
      <h2>Interview Experiences</h2>
      {items.length === 0 && <p>No experiences yet.</p>}
      <ul>
        {items.map((it) => (
          <li key={it.id}>
            <Link to={`/experiences/${it.id}`}>{it.company} - {it.role} {it.isPremium ? "(Premium)" : ""}</Link>
          </li>
        ))}
      </ul>
    </div>
  );
}
