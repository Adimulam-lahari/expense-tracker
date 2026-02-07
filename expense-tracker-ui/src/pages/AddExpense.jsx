import { useState } from "react";
import { addExpense } from "../api/expenses";
import { useNavigate } from "react-router-dom";
import "./Form.css";

export default function AddExpense() {
  const navigate = useNavigate();

  const [expense, setExpense] = useState({
    title: "",
    category: "",
    amount: "",
    date: "",
  });

  const handleChange = (e) => {
    setExpense({ ...expense, [e.target.name]: e.target.value });
  };

  const handleSubmit = (e) => {
    e.preventDefault();

    addExpense(expense)
      .then(() => navigate("/expenses"))
      .catch((err) => console.error(err));
  };

  return (
    <div className="form-container">
      <h1>Add Expense</h1>

      <form onSubmit={handleSubmit} className="expense-form">
        <label>Title</label>
        <input
          type="text"
          name="title"
          required
          value={expense.title}
          onChange={handleChange}
        />

        <label>Category</label>
        <select
          name="category"
          required
          value={expense.category}
          onChange={handleChange}
        >
          <option value="">Select Category</option>
          <option>Home</option>
          <option>Food</option>
          <option>Travel</option>
          <option>Health</option>
          <option>Shopping</option>
        </select>

        <label>Amount</label>
        <input
          type="number"
          name="amount"
          required
          value={expense.amount}
          onChange={handleChange}
        />

        <label>Date</label>
        <input
          type="date"
          name="date"
          required
          value={expense.date}
          onChange={handleChange}
        />

        <button type="submit" className="btn-save">
          Save Expense
        </button>
      </form>
    </div>
  );
}
