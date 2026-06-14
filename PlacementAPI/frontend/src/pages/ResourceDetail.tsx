import { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import api from "../services/api";

export default function ResourceDetail() {
  const { id } = useParams();
  const navigate = useNavigate();
  const [item, setItem] = useState<any>(null);

  useEffect(() => {
    if (!id) return;
    api.get(`/resources/${id}`).then((res) => setItem(res.data)).catch((err) => {
      if (err.response && err.response.status === 403) navigate('/subscription');
      else setItem(null);
    });
  }, [id]);

  if (!item) return <div style={{ padding: 20 }}>Loading...</div>;

  return (
    <div style={{ padding: 20 }}>
      <h2>{item.title}</h2>
      <div dangerouslySetInnerHTML={{ __html: item.content || item.body || '' }} />
    </div>
  );
}
