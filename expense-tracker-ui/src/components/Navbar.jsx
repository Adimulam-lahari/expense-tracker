import { Link } from "react-router-dom";

export default function Navbar() {
  return (
    <div className="nav">
      <h2>Expense Tracker</h2>

      <ul>
        <li><Link to="/">Dashboard</Link></li>
        <li><Link to="/expenses">All Expenses</Link></li>
        <li><Link to="/add">Add Expense</Link></li>
        <li><Link to="/reports">Reports</Link></li>
        <li><Link to="/budget">BudgetSettings</Link></li>
      
      </ul>
    </div>
  );
}
