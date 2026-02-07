import { useEffect, useState } from "react";
import { getAllExpenses } from "../api/expenses";
import {
  BarChart, Bar,
  PieChart, Pie, Cell,
  LineChart, Line,
  XAxis, YAxis, Tooltip,
  ResponsiveContainer,
  Legend
} from "recharts";
import Loader from "../components/Loader";

const COLORS = ["#4f46e5", "#10b981", "#f59e0b", "#ef4444", "#3b82f6"];

export default function Reports() {
  const [loading, setLoading] = useState(true);
  const [expenses, setExpenses] = useState([]);

  useEffect(() => {
    getAllExpenses()
      .then((res) => setExpenses(res.data))
      .finally(() => setLoading(false));
  }, []);

  if (loading) return <Loader />;

  if (!expenses.length)
    return <h2>No data available for reports.</h2>;

  // CATEGORY SUMMARY
  const categorySummary = expenses.reduce((acc, e) => {
    const found = acc.find((x) => x.category === e.category);
    if (found) found.amount += Number(e.amount);
    else acc.push({ category: e.category, amount: Number(e.amount) });
    return acc;
  }, []);

  // MONTHLY SUMMARY
  const monthly = expenses.reduce((acc, e) => {
    const month = new Date(e.date).toLocaleString("default", { month: "short" });
    const existing = acc.find((x) => x.month === month);
    if (existing) existing.amount += Number(e.amount);
    else acc.push({ month, amount: Number(e.amount) });
    return acc;
  }, []);

  // SUMMARY CARDS
  const total = expenses.reduce((s, e) => s + Number(e.amount), 0);
  const maxExpense = Math.max(...expenses.map((e) => Number(e.amount)));
  const avgExpense = total / expenses.length;

  return (
    <div className="fade">
      <h1>Reports & Analytics</h1>

      {/* SUMMARY CARDS */}
      <div style={{ display: "flex", gap: "20px", margin: "20px 0" }}>
        <div className="card" style={{ flex: 1 }}>
          <h3>Total Spent</h3>
          <p style={{ fontSize: "28px" }}>₹{total.toLocaleString()}</p>
        </div>

        <div className="card" style={{ flex: 1 }}>
          <h3>Highest Expense</h3>
          <p style={{ fontSize: "28px" }}>₹{maxExpense.toLocaleString()}</p>
        </div>

        <div className="card" style={{ flex: 1 }}>
          <h3>Average Expense</h3>
          <p style={{ fontSize: "28px" }}>₹{Math.round(avgExpense).toLocaleString()}</p>
        </div>
      </div>

      {/* CATEGORY PIE CHART */}
      <h2>Category Distribution</h2>
      <div className="card" style={{ height: 350 }}>
        <ResponsiveContainer>
          <PieChart>
            <Pie
              data={categorySummary}
              dataKey="amount"
              nameKey="category"
              outerRadius={120}
              label
            >
              {categorySummary.map((_, i) => (
                <Cell key={i} fill={COLORS[i % COLORS.length]} />
              ))}
            </Pie>
            <Tooltip />
            <Legend />
          </PieChart>
        </ResponsiveContainer>
      </div>

      {/* MONTHLY BAR CHART */}
      <h2 style={{ marginTop: "30px" }}>Monthly Spending</h2>
      <div className="card" style={{ height: 350 }}>
        <ResponsiveContainer>
          <BarChart data={monthly}>
            <XAxis dataKey="month" />
            <Tooltip />
            <Bar dataKey="amount" fill="#4f46e5" />
          </BarChart>
        </ResponsiveContainer>
      </div>

      {/* TREND LINE */}
      <h2 style={{ marginTop: "30px" }}>Spending Trend</h2>
      <div className="card" style={{ height: 350 }}>
        <ResponsiveContainer>
          <LineChart data={monthly}>
            <XAxis dataKey="month" />
            <YAxis />
            <Tooltip />
            <Legend />
            <Line type="monotone" dataKey="amount" stroke="#10b981" strokeWidth={3} />
          </LineChart>
        </ResponsiveContainer>
      </div>
    </div>
  );
}
