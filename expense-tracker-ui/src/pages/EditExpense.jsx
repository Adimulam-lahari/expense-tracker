import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { getExpenseById, updateExpense } from "../api/expenses";
import Loader from "../components/Loader";

export default function EditExpense() {
  const { id } = useParams();
  const navigate = useNavigate();

  const [expense, setExpense] = useState({
    title: "",
    category: "",
    amount: "",
    date: "",
  });

  const [loading, setLoading] = useState(true);

  useEffect(() => {
    getExpenseById(id)
      .then((res) => {
        const data = res.data;
        setExpense({
          title: data.title,
          category: data.category,
          amount: data.amount,
          date: data.date.split("T")[0], // format yyyy-mm-dd
        });
      })
      .finally(() => setLoading(false));
  }, [id]);

  const handleChange = (e) => {
    setExpense({ ...expense, [e.target.name]: e.target.value });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (!expense.title || !expense.amount || !expense.category) {
      alert("Please fill all fields");
      return;
    }

    await updateExpense(id, expense);
    alert("Expense updated successfully!");
    navigate("/expenses");
  };

  if (loading) return <Loader />;

  return (
    <div className="fade">
      <h1>Edit Expense</h1>

      <form className="formCard" onSubmit={handleSubmit}>
        <label>Title</label>
        <input
          type="text"
          name="title"
          value={expense.title}
          onChange={handleChange}
          required
        />

        <label>Category</label>
        <select
          name="category"
          value={expense.category}
          onChange={handleChange}
          required
        >
          <option value="">Select...</option>
          <option value="Home">Home</option>
          <option value="Food">Food</option>
          <option value="Travel">Travel</option>
          <option value="Health">Health</option>
          <option value="Shopping">Shopping</option>
          <option value="Other">Other</option>
        </select>

        <label>Amount</label>
        <input
          type="number"
          name="amount"
          value={expense.amount}
          onChange={handleChange}
          required
        />

        <label>Date</label>
        <input
          type="date"
          name="date"
          value={expense.date}
          onChange={handleChange}
          required
        />

        <button className="primaryBtn" type="submit">
          Update Expense
        </button>
      </form>
    </div>
  );
}
