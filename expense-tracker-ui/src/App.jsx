import { Routes, Route } from "react-router-dom";
import AppLayout from "./layouts/AppLayout";
import "./App.css";

import Dashboard from "./pages/Dashboard";
import AddExpense from "./pages/AddExpense";
import EditExpense from "./pages/EditExpense";
import AllExpenses from "./pages/AllExpenses";
import Reports from "./pages/Reports";
import BudgetSettings from "./pages/BudgetSettings";

export default function App() {
  return (
    <Routes>
      <Route element={<AppLayout />}>
        <Route path="/" element={<Dashboard />} />
        <Route path="/add" element={<AddExpense />} />
        <Route path="/edit/:id" element={<EditExpense />} />
        <Route path="/expenses" element={<AllExpenses />} />
        <Route path="/reports" element={<Reports />} />
        <Route path="/budget" element={<BudgetSettings />} />
      </Route>
    </Routes>
  );
}
