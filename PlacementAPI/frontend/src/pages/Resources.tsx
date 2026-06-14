import { useEffect, useState } from "react";
import api from "../services/api";
import { Link, useNavigate } from "react-router-dom";

export default function Resources() {
  const [items, setItems] = useState<any[]>([]);
  const navigate = useNavigate();

  useEffect(() => {
    api.get("/resources").then((res) => setItems(res.data)).catch((err) => {
      if (err.response && err.response.status === 403) {
        navigate('/subscription');
      } else setItems([]);
    });
  }, []);

  return (
    <div style={{ padding: 20 }}>
      <h2>Resources</h2>
      {items.length === 0 && <p>No resources yet.</p>}
      <ul>
        {items.map((it) => (
          <li key={it.id}>
            <Link to={`/resources/${it.id}`}>{it.title} {it.isPremium ? '(Premium)' : ''}</Link>
          </li>
        ))}
      </ul>
    </div>
  );
}
