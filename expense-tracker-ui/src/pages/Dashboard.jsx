import { useEffect, useState } from "react";
import { getAllExpenses } from "../api/expenses";
import { getBudgetByYear } from "../api/budgets";
import {
  BarChart,
  Bar,
  XAxis,
  Tooltip,
  ResponsiveContainer,
  PieChart,
  Pie,
  Cell,
} from "recharts";
import DashboardSkeleton from "../components/DashboardSkeleton";

const COLORS = ["#4f46e5", "#10b981", "#f59e0b", "#ef4444", "#3b82f6"];

export default function Dashboard() {
  const [loading, setLoading] = useState(true);
  const [expenses, setExpenses] = useState([]);
  const [selectedYear, setSelectedYear] = useState(new Date().getFullYear());
  const [selectedMonth, setSelectedMonth] = useState(new Date().getMonth());
  const [budgetData, setBudgetData] = useState(null);

  useEffect(() => {
    loadData();
  }, [selectedYear]);

  const loadData = async () => {
    setLoading(true);
    try {
      const expensesRes = await getAllExpenses();
      setExpenses(expensesRes.data || []);

      const budgetRes = await getBudgetByYear(selectedYear);
      if (budgetRes.data) {
        setBudgetData(budgetRes.data);
      }
    } catch (error) {
      console.log("Error loading data:", error);
      // Use defaults if API fails
      setBudgetData(null);
    } finally {
      setLoading(false);
    }
  };

  if (loading) return <DashboardSkeleton />;

  // Filter expenses by selected year and month
  const monthExpenses = expenses.filter(
    (e) =>
      new Date(e.date).getFullYear() === selectedYear &&
      new Date(e.date).getMonth() === selectedMonth
  );

  // All expenses total
  const total = expenses.reduce((s, e) => s + Number(e.amount), 0);

  // Category breakdown
  const categoryData = expenses.reduce((acc, e) => {
    const f = acc.find(x => x.category === e.category);
    if (f) f.total += Number(e.amount);
    else acc.push({ category: e.category, total: Number(e.amount) });
    return acc;
  }, []);

  // Top spending categories
  const topCategories = [...categoryData].sort((a, b) => b.total - a.total).slice(0, 3);

  // Month spending breakdown
  const monthlyBreakdown = expenses.reduce((acc, e) => {
    const date = new Date(e.date);
    if (date.getFullYear() === selectedYear) {
      const monthIdx = date.getMonth();
      const monthName = new Date(selectedYear, monthIdx).toLocaleString("default", { month: "short" });
      const found = acc.find(x => x.month === monthName && x.monthIdx === monthIdx);
      if (found) found.amount += Number(e.amount);
      else acc.push({ month: monthName, monthIdx, amount: Number(e.amount) });
    }
    return acc;
  }, []).sort((a, b) => a.monthIdx - b.monthIdx);

  // Current month stats
  const monthTotal = monthExpenses.reduce((s, e) => s + Number(e.amount), 0);
  const monthAvg = monthExpenses.length > 0 ? monthTotal / monthExpenses.length : 0;
  const monthMax = monthExpenses.length > 0 ? Math.max(...monthExpenses.map(e => Number(e.amount))) : 0;

  // Previous month comparison
  const prevMonthIdx = selectedMonth === 0 ? 11 : selectedMonth - 1;
  const prevMonthYear = selectedMonth === 0 ? selectedYear - 1 : selectedYear;
  const prevMonthExpenses = expenses.filter(
    (e) =>
      new Date(e.date).getFullYear() === prevMonthYear &&
      new Date(e.date).getMonth() === prevMonthIdx
  );
  const prevMonthTotal = prevMonthExpenses.reduce((s, e) => s + Number(e.amount), 0);
  const monthDiff = prevMonthTotal > 0 ? ((monthTotal - prevMonthTotal) / prevMonthTotal * 100).toFixed(1) : 0;

  // Daily average
  const daysInMonth = new Date(selectedYear, selectedMonth + 1, 0).getDate();
  const dailyAvg = monthTotal / daysInMonth;

  // Recent transactions
  const recentTransactions = [...monthExpenses]
    .sort((a, b) => new Date(b.date) - new Date(a.date))
    .slice(0, 5);

  // Budget data from API with fallback to defaults
  const defaultBudgetData = {
    monthlyBudget: 20000,
    categoryBudgets: {
      Food: 6000,
      Travel: 8000,
      Home: 7000,
      Health: 4000,
      Shopping: 5000,
    },
  };

  let parsedCategoryBudgets = defaultBudgetData.categoryBudgets;
  if (budgetData?.categoryBudgetsJson) {
    try {
      parsedCategoryBudgets = typeof budgetData.categoryBudgetsJson === 'string'
        ? JSON.parse(budgetData.categoryBudgetsJson)
        : budgetData.categoryBudgetsJson;
    } catch (e) {
      console.log("Could not parse categoryBudgetsJson, using defaults");
    }
  }

  const monthlyBudget = budgetData?.monthlyBudget || 20000;
  const categoryBudgets = parsedCategoryBudgets;
  
  const budgetRemaining = monthlyBudget - monthTotal;
  const budgetUsedPercent = (monthTotal / monthlyBudget * 100).toFixed(1);

  const categoryUsage = Object.entries(categoryBudgets).map(([cat, budget]) => {
    const spent = monthExpenses
      .filter(e => e.category === cat)
      .reduce((sum, e) => sum + Number(e.amount), 0);
    return {
      category: cat,
      budget,
      spent,
      remaining: budget - spent,
      isOver: spent > budget,
    };
  });

  return (
    <div className="fade" style={{ padding: "20px" }}>
      <h1 style={{ marginBottom: 24 }}>Dashboard</h1>

      {/* MAIN STATS */}
      <div style={{ display: "grid", gridTemplateColumns: "repeat(auto-fit, minmax(200px, 1fr))", gap: "16px", marginBottom: "24px" }}>
        <div className="card" style={{ padding: "16px" }}>
          <h3 style={{ fontSize: "14px", color: "#666", marginBottom: "8px" }}>Total Expenses</h3>
          <p style={{ fontSize: "24px", fontWeight: "bold" }}>₹{total.toLocaleString()}</p>
        </div>

        <div className="card" style={{ padding: "16px" }}>
          <h3 style={{ fontSize: "14px", color: "#666", marginBottom: "8px" }}>Total Entries</h3>
          <p style={{ fontSize: "24px", fontWeight: "bold" }}>{expenses.length}</p>
        </div>

        <div className="card" style={{ padding: "16px" }}>
          <h3 style={{ fontSize: "14px", color: "#666", marginBottom: "8px" }}>Avg Daily Spend</h3>
          <p style={{ fontSize: "24px", fontWeight: "bold" }}>₹{dailyAvg.toFixed(0)}</p>
        </div>

        <div className="card" style={{ padding: "16px" }}>
          <h3 style={{ fontSize: "14px", color: "#666", marginBottom: "8px" }}>This Month Entries</h3>
          <p style={{ fontSize: "24px", fontWeight: "bold" }}>{monthExpenses.length}</p>
        </div>
      </div>

      {/* MONTH SELECTOR & BUDGET */}
      <div style={{ display: "grid", gridTemplateColumns: "repeat(auto-fit, minmax(250px, 1fr))", gap: "16px", marginBottom: "24px" }}>
        <div className="card" style={{ padding: "16px" }}>
          <h3 style={{ fontSize: "14px", marginBottom: "12px" }}>Select Year</h3>
          <select
            value={selectedYear}
            onChange={(e) => setSelectedYear(Number(e.target.value))}
            style={{
              width: "100%",
              padding: "8px",
              borderRadius: "6px",
              border: "1px solid #d1d5db",
              background: "#ffffff",
              color: "#111827",
              fontSize: "14px",
            }}
          >
            {[2024, 2025, 2026, 2027].map((y) => (
              <option key={y} value={y}>{y}</option>
            ))}
          </select>
        </div>

        <div className="card" style={{ padding: "16px" }}>
          <h3 style={{ fontSize: "14px", marginBottom: "12px" }}>Select Month</h3>
          <select
            value={selectedMonth}
            onChange={(e) => setSelectedMonth(Number(e.target.value))}
            style={{
              width: "100%",
              padding: "8px",
              borderRadius: "6px",
              border: "1px solid #d1d5db",
              background: "#ffffff",
              color: "#111827",
              fontSize: "14px",
            }}
          >
            {["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"].map((m, i) => (
              <option key={i} value={i}>{m}</option>
            ))}
          </select>
        </div>

        <div className="card" style={{ padding: "16px" }}>
          <h3 style={{ fontSize: "14px", color: "#666", marginBottom: "8px" }}>Monthly Spending</h3>
          <p style={{ fontSize: "24px", fontWeight: "bold" }}>₹{monthTotal.toLocaleString()}</p>
          <p style={{ fontSize: "12px", color: "#999", marginTop: "4px" }}>of ₹{monthlyBudget.toLocaleString()} budget</p>
        </div>

        <div className="card" style={{ padding: "16px" }}>
          <h3 style={{ fontSize: "14px", color: "#666", marginBottom: "8px" }}>Budget Remaining</h3>
          <p style={{ fontSize: "24px", fontWeight: "bold", color: budgetRemaining >= 0 ? "#10b981" : "#dc2626" }}>
            ₹{Math.abs(budgetRemaining).toLocaleString()}
          </p>
          <p style={{ fontSize: "12px", color: "#999", marginTop: "4px" }}>{budgetUsedPercent}% used</p>
        </div>

        <div className="card" style={{ padding: "16px" }}>
          <h3 style={{ fontSize: "14px", color: "#666", marginBottom: "8px" }}>vs Last Month</h3>
          <p style={{ fontSize: "24px", fontWeight: "bold", color: monthDiff > 0 ? "#dc2626" : "#10b981" }}>
            {monthDiff > 0 ? "+" : ""}{monthDiff}%
          </p>
          <p style={{ fontSize: "12px", color: "#999", marginTop: "4px" }}>
            {monthDiff > 0 ? "More" : "Less"} than last month
          </p>
        </div>
      </div>

      {/* CHARTS */}
      <div style={{ display: "grid", gridTemplateColumns: "repeat(auto-fit, minmax(300px, 1fr))", gap: "16px", marginBottom: "24px" }}>
        <div className="card" style={{ padding: "16px", height: "300px" }}>
          <h3 style={{ marginBottom: "12px" }}>Category Breakdown</h3>
          <ResponsiveContainer width="100%" height="100%">
            <BarChart data={categoryData}>
              <XAxis dataKey="category" />
              <Tooltip />
              <Bar dataKey="total" fill="#4f46e5" animationDuration={900} />
            </BarChart>
          </ResponsiveContainer>
        </div>

        <div className="card" style={{ padding: "16px", height: "300px" }}>
          <h3 style={{ marginBottom: "12px" }}>Top Spending</h3>
          <ResponsiveContainer width="100%" height="100%">
            <PieChart>
              <Pie
                data={topCategories}
                dataKey="total"
                nameKey="category"
                outerRadius={80}
                label
              >
                {topCategories.map((_, i) => (
                  <Cell key={i} fill={COLORS[i % COLORS.length]} />
                ))}
              </Pie>
              <Tooltip />
            </PieChart>
          </ResponsiveContainer>
        </div>
      </div>

      {/* MONTHLY BREAKDOWN & BUDGET ALERTS */}
      <div style={{ display: "grid", gridTemplateColumns: "repeat(auto-fit, minmax(300px, 1fr))", gap: "16px", marginBottom: "24px" }}>
        <div className="card" style={{ padding: "16px" }}>
          <h3 style={{ marginBottom: "12px" }}>Yearly Breakdown</h3>
          <ResponsiveContainer width="100%" height={250}>
            <BarChart data={monthlyBreakdown}>
              <XAxis dataKey="month" />
              <Tooltip />
              <Bar dataKey="amount" fill="#f59e0b" animationDuration={900} />
            </BarChart>
          </ResponsiveContainer>
        </div>

        <div className="card" style={{ padding: "16px" }}>
          <h3 style={{ marginBottom: "12px", fontSize: "16px" }}>Category Budget Alerts</h3>
          <div style={{ display: "flex", flexDirection: "column", gap: "8px", maxHeight: "250px", overflowY: "auto" }}>
            {categoryUsage.map((cat) => (
              <div
                key={cat.category}
                style={{
                  padding: "8px",
                  background: cat.isOver ? "#fee2e2" : "#f0fdf4",
                  borderRadius: "6px",
                  fontSize: "12px",
                  borderLeft: `3px solid ${cat.isOver ? "#dc2626" : "#10b981"}`,
                }}
              >
                <div style={{ fontWeight: "bold", marginBottom: "2px" }}>
                  {cat.isOver ? "⚠️" : "✓"} {cat.category}
                </div>
                <div style={{ fontSize: "11px", color: "#666" }}>
                  ₹{cat.spent} / ₹{cat.budget}
                </div>
              </div>
            ))}
          </div>
        </div>
      </div>

      {/* RECENT TRANSACTIONS */}
      <div className="card" style={{ padding: "16px", marginBottom: "24px" }}>
        <h3 style={{ marginBottom: "12px" }}>Recent Transactions (This Month)</h3>
        {recentTransactions.length > 0 ? (
          <div style={{ display: "flex", flexDirection: "column", gap: "8px" }}>
            {recentTransactions.map((exp) => (
              <div
                key={exp.id}
                style={{
                  display: "flex",
                  justifyContent: "space-between",
                  alignItems: "center",
                  padding: "8px",
                  background: "#f9fafb",
                  borderRadius: "6px",
                  fontSize: "13px",
                }}
              >
                <div>
                  <div style={{ fontWeight: "500" }}>{exp.title}</div>
                  <div style={{ fontSize: "11px", color: "#999" }}>
                    {exp.category} • {new Date(exp.date).toLocaleDateString()}
                  </div>
                </div>
                <div style={{ fontWeight: "bold", color: "#4f46e5" }}>
                  ₹{Number(exp.amount).toLocaleString()}
                </div>
              </div>
            ))}
          </div>
        ) : (
          <p style={{ color: "#999", fontSize: "13px" }}>No transactions this month</p>
        )}
      </div>

      {/* TOP SPENDING CATEGORIES DETAIL */}
      <div className="card" style={{ padding: "16px" }}>
        <h3 style={{ marginBottom: "12px" }}>Top Spending Categories</h3>
        <div style={{ display: "grid", gridTemplateColumns: "repeat(auto-fit, minmax(150px, 1fr))", gap: "12px" }}>
          {topCategories.map((cat, idx) => (
            <div
              key={cat.category}
              style={{
                padding: "12px",
                background: `${COLORS[idx]}20`,
                borderRadius: "8px",
                borderLeft: `4px solid ${COLORS[idx]}`,
              }}
            >
              <div style={{ fontWeight: "bold", fontSize: "14px", marginBottom: "4px" }}>
                {cat.category}
              </div>
              <div style={{ fontSize: "16px", fontWeight: "bold", color: COLORS[idx] }}>
                ₹{cat.total.toLocaleString()}
              </div>
              <div style={{ fontSize: "11px", color: "#999", marginTop: "2px" }}>
                {((cat.total / total) * 100).toFixed(1)}% of total
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
}
