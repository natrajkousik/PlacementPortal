import { useState } from "react";
import { useNavigate } from "react-router-dom";
import api from "../services/api";

export default function Subscription() {
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  async function handleSubscribe() {
    setLoading(true);
    try {
      const res = await api.post("/subscription/create-order");
      const { orderId, amountPaisa, receipt } = res.data;
      const amountRupees = (amountPaisa / 100).toFixed(2);

      if (!confirm(`Proceed to pay ₹${amountRupees}?`)) {
        setLoading(false);
        return;
      }

      const options: any = {
        key: import.meta.env.VITE_RAZORPAY_KEY || "",
        amount: amountPaisa,
        currency: "INR",
        order_id: orderId,
        name: "Placement Premium",
        description: `Subscription - ${receipt}`,
        handler: async function (response: any) {
            try {
            await api.post("/subscription/verify", {
              OrderId: response.razorpay_order_id,
              PaymentId: response.razorpay_payment_id,
              Signature: response.razorpay_signature,
            });
            alert("Subscription activated");
            navigate("/profile");
          } catch (e) {
            console.error(e);
            alert("Payment succeeded but verification failed. Please contact support.");
          }
        },
        modal: {
          ondismiss: function () {
            setLoading(false);
          },
        },
      };

      // @ts-ignore
      const rzp = new window.Razorpay(options);
      rzp.open();
    } catch (err) {
      console.error(err);
      alert("Unable to start subscription");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div style={{ padding: 20 }}>
      <h2>Subscribe</h2>
      <p>Get access to premium content for a monthly fee.</p>
      <button onClick={handleSubscribe} disabled={loading}>{loading ? "Processing..." : "Subscribe with Razorpay"}</button>
    </div>
  );
}
