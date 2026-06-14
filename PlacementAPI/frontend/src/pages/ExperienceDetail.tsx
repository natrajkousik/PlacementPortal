import { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import api from "../services/api";

export default function ExperienceDetail() {
  const { id } = useParams();
  const navigate = useNavigate();
  const [item, setItem] = useState<any>(null);

  useEffect(() => {
    if (!id) return;
    api.get(`/interview-experiences/${id}`).then((res) => setItem(res.data)).catch((err) => {
      if (err.response && err.response.status === 403) {
        // premium - redirect to subscription
        navigate("/subscription");
      } else {
        setItem(null);
      }
    });
  }, [id]);

  if (!item) return <div style={{ padding: 20 }}>Loading...</div>;

  return (
    <div style={{ padding: 20 }}>
      <h2>{item.company} - {item.role}</h2>
      <p>Difficulty: {item.difficulty}</p>
      <p>{item.description}</p>
      {item.salary && <p>Salary: {item.salary}</p>}
    </div>
  );
}
