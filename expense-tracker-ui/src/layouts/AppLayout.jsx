import { Link, Outlet, useLocation } from "react-router-dom";
import "./layout.css";
import useDarkMode from "../hooks/useDarkMode";

export default function AppLayout() {
  const location = useLocation(); // ✅ FIXED
  const pathname = location.pathname;

  const [darkMode, toggleDarkMode] = useDarkMode();

  return (
    <div className="layout">
      {/* SIDEBAR */}
      <aside className="sidebar">
        <h2 className="logo">💰 Expense</h2>

        <nav>
          <Link className={pathname === "/" ? "active" : ""} to="/">Dashboard</Link>
          <Link className={pathname === "/add" ? "active" : ""} to="/add">Add Expense</Link>
          <Link className={pathname === "/expenses" ? "active" : ""} to="/expenses">All Expenses</Link>
          <Link className={pathname === "/reports" ? "active" : ""} to="/reports">Reports</Link>
          <Link className={pathname === "/budget" ? "active" : ""} to="/budget">Budget Settings</Link>
        </nav>
      </aside>

      {/* MAIN CONTENT */}
      <main className="main">
        <header className="topbar">
          <span className="headerTitle">📊 Expense Tracker</span>

          <button className="themeToggle" onClick={toggleDarkMode}>
            {darkMode ? "🌙 Dark" : "☀️ Light"}
          </button>
        </header>

        <div className="content">
          <Outlet />
        </div>
      </main>
    </div>
  );
}
