import { useEffect, useState } from "react";
import { getAllExpenses } from "../api/expenses";
import { getBudgetByYear, saveBudget, updateBudgetByYear } from "../api/budgets";
import "./Form.css";

export default function BudgetSettings() {
  const [year, setYear] = useState(new Date().getFullYear());
  const [month, setMonth] = useState(null); // null = current month
  const [monthlyBudget, setMonthlyBudget] = useState(20000);
  const [expenses, setExpenses] = useState([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);

  const [categoryBudgets, setCategoryBudgets] = useState({
    Food: 6000,
    Travel: 8000,
    Home: 7000,
    Health: 4000,
    Shopping: 5000,
  });

  /* ===== LOAD BUDGET FROM API ===== */
  useEffect(() => {
    loadBudget();
  }, [year]);

  const loadBudget = async () => {
    setLoading(true);
    try {
      const response = await getBudgetByYear(year);
      if (response.data) {
        setMonthlyBudget(response.data.monthlyBudget || 20000);
        
        // Parse categoryBudgetsJson if it's a string, otherwise use as is
        let parsedCategories = {
          Food: 6000,
          Travel: 8000,
          Home: 7000,
          Health: 4000,
          Shopping: 5000,
        };
        
        if (response.data.categoryBudgetsJson) {
          try {
            parsedCategories = typeof response.data.categoryBudgetsJson === 'string' 
              ? JSON.parse(response.data.categoryBudgetsJson)
              : response.data.categoryBudgetsJson;
          } catch (e) {
            console.log("Could not parse categoryBudgetsJson, using defaults");
          }
        }
        
        setCategoryBudgets(parsedCategories);
      }
    } catch (error) {
      console.log("No budget found, using defaults");
      // Keep default values if no budget exists
    } finally {
      setLoading(false);
    }
  };

  /* ===== SAVE BUDGET TO API ===== */
  const saveBudgetData = async () => {
    setSaving(true);
    try {
      const budgetData = {
        year,
        monthlyBudget,
        categoryBudgetsJson: JSON.stringify(categoryBudgets),
      };
      
      // Try to update first (if budget exists for this year)
      try {
        await updateBudgetByYear(year, budgetData);
        alert("Budget updated successfully!");
      } catch (updateError) {
        // If update fails (404), create new budget
        if (updateError.response?.status === 404) {
          await saveBudget(budgetData);
          alert("Budget saved successfully!");
        } else {
          throw updateError;
        }
      }
      
      // Reload to confirm changes
      loadBudget();
    } catch (error) {
      console.error("Error saving budget:", error);
      alert("Error saving budget. Check console for details.");
    } finally {
      setSaving(false);
    }
  };

  /* ===== LOAD EXPENSES ===== */
  useEffect(() => {
    getAllExpenses().then((res) => setExpenses(res.data || []));
  }, []);

  const effectiveMonth =
    month === null ? new Date().getMonth() : month;

  /* ===== CALCULATIONS ===== */
  const getCategoryUsage = (category) =>
    expenses
      .filter(
        (e) =>
          new Date(e.date).getFullYear() === year &&
          new Date(e.date).getMonth() === effectiveMonth &&
          e.category === category
      )
      .reduce((sum, e) => sum + Number(e.amount), 0);

  const monthlySpent = expenses
    .filter(
      (e) =>
        new Date(e.date).getFullYear() === year &&
        new Date(e.date).getMonth() === effectiveMonth
    )
    .reduce((sum, e) => sum + Number(e.amount), 0);

  /* ===== UI ===== */
  return (
    <div className="form-container">
      <h1>Budget Settings</h1>

      {/* YEAR & MONTH */}
      <div className="card" style={{ padding: "24px" }}>
        <h3>Select Year & Month</h3>

        <select value={year} onChange={(e) => setYear(Number(e.target.value))} style={{ padding: "10px 12px", borderRadius: "6px", border: "1px solid #d1d5db", background: "#ffffff", fontSize: "14px", cursor: "pointer", color: "#111827" }}>
          {[2024, 2025, 2026, 2027].map((y) => (
            <option key={y} value={y}>{y}</option>
          ))}
        </select>

        <select
          value={month ?? ""}
          onChange={(e) =>
            setMonth(e.target.value === "" ? null : Number(e.target.value))
          }
          style={{ marginTop: 12, padding: "10px 12px", borderRadius: "6px", border: "1px solid #d1d5db", background: "#ffffff", fontSize: "14px", cursor: "pointer", color: "#111827" }}
        >
          <option value="">Current Month</option>
          {[
            "January","February","March","April","May","June",
            "July","August","September","October","November","December"
          ].map((m, i) => (
            <option key={i} value={i}>{m}</option>
          ))}
        </select>
      </div>

      {/* MONTHLY BUDGET */}
      <div className="card" style={{ marginTop: 20, padding: "24px" }}>
        <h3>{monthlySpent > monthlyBudget ? "⚠️" : "✓"} Monthly Budget</h3>
        <input
          type="number"
          value={monthlyBudget}
          onChange={(e) => setMonthlyBudget(Number(e.target.value))}
          style={{ padding: "10px 12px", borderRadius: "6px", border: "1px solid #d1d5db", background: "#ffffff", fontSize: "14px", width: "150px", color: "#111827" }}
        />
        <p style={{ marginTop: 12, color: monthlySpent > monthlyBudget ? "#dc2626" : "#666" }}>
          Used ₹{monthlySpent.toLocaleString()} / ₹
          {monthlyBudget.toLocaleString()}
        </p>
      </div>

      {/* CATEGORY BUDGETS */}
      <div className="card" style={{ marginTop: 20 }}>
        <h3>Category-wise Budget</h3>

        {Object.entries(categoryBudgets).map(([category, budget]) => {
          const used = getCategoryUsage(category);
          const isOverBudget = used > budget;

          return (
            <div
              key={category}
              style={{
                display: "flex",
                justifyContent: "space-between",
                alignItems: "center",
                marginBottom: 16,
                padding: "12px",
                background: "#f9fafb",
                borderRadius: "6px",
                border: `1px solid ${isOverBudget ? "#fee2e2" : "#e5e7eb"}`,
              }}
            >
              <div>
                <strong style={{ fontSize: "15px" }}>
                  {isOverBudget ? "⚠️" : "✓"} {category}
                </strong>
                <p style={{ fontSize: 13, marginTop: "4px", color: isOverBudget ? "#dc2626" : "#666" }}>
                  Used ₹{used.toLocaleString()} / ₹{budget.toLocaleString()}
                </p>
              </div>

              <input
                type="number"
                value={budget}
                onChange={(e) =>
                  setCategoryBudgets({
                    ...categoryBudgets,
                    [category]: Number(e.target.value),
                  })
                }
                style={{ width: 120, padding: "8px 10px", borderRadius: "6px", border: "1px solid #d1d5db", background: "#ffffff", color: "#111827" }}
              />
            </div>
          );
        })}
      </div>

      {/* SAVE BUTTON */}
      <div style={{ marginTop: 20 }}>
        <button
          onClick={saveBudgetData}
          disabled={saving || loading}
          style={{
            padding: "12px 32px",
            background: "#4f46e5",
            color: "white",
            border: "none",
            borderRadius: "8px",
            fontSize: "16px",
            fontWeight: "bold",
            cursor: saving || loading ? "not-allowed" : "pointer",
            opacity: saving || loading ? 0.6 : 1,
          }}
        >
          {saving ? "Saving..." : "Save Budget"}
        </button>
      </div>
    </div>
  );
}
