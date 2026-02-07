import { useState, useEffect } from "react";
import { getAllExpenses } from "../api/expenses";
import "./ExpenseTable.css";
import Loader from "./Loader";

export default function ExpenseTable() {
  const [loading, setLoading] = useState(true);
  const [expenses, setExpenses] = useState([]);
  const [sortConfig, setSortConfig] = useState({ key: "id", direction: "asc" });
  const [page, setPage] = useState(1);

  const itemsPerPage = 7;

  useEffect(() => {
    getAllExpenses()
      .then((res) => setExpenses(res.data))
      .finally(() => setLoading(false));
  }, []);

  if (loading) return <Loader />;

  // Sorting logic
  const sortedExpenses = [...expenses].sort((a, b) => {
    const { key, direction } = sortConfig;
    const order = direction === "asc" ? 1 : -1;

    if (a[key] < b[key]) return -order;
    if (a[key] > b[key]) return order;
    return 0;
  });

  // Pagination logic
  const startIndex = (page - 1) * itemsPerPage;
  const paginatedExpenses = sortedExpenses.slice(
    startIndex,
    startIndex + itemsPerPage
  );

  const totalPages = Math.ceil(expenses.length / itemsPerPage);

  const changeSort = (key) => {
    setSortConfig((current) => ({
      key,
      direction:
        current.key === key && current.direction === "asc" ? "desc" : "asc",
    }));
  };

  // CSV Export
  const exportCSV = () => {
    const rows = [
      ["ID", "Title", "Category", "Amount", "Date"],
      ...expenses.map((e) => [
        e.id,
        e.title,
        e.category,
        e.amount,
        e.date.split("T")[0],
      ]),
    ];

    const csvContent =
      "data:text/csv;charset=utf-8," +
      rows.map((row) => row.join(",")).join("\n");

    const link = document.createElement("a");
    link.href = encodeURI(csvContent);
    link.download = "expenses.csv";
    link.click();
  };

  // PDF Export
  const exportPDF = async () => {
    const { jsPDF } = await import("jspdf");
    const doc = new jsPDF();

    doc.text("Expense Report", 10, 10);

    expenses.forEach((e, i) => {
      doc.text(
        `${e.id} | ${e.title} | ${e.category} | ₹${e.amount}`,
        10,
        20 + i * 8
      );
    });

    doc.save("expenses.pdf");
  };

  return (
    <div className="tableCard">
      <div style={{ display: "flex", justifyContent: "flex-end", gap: "10px" }}>
        <button className="exportBtn" onClick={exportCSV}>
          📄 Export CSV
        </button>
        <button className="exportBtn" onClick={exportPDF}>
          📕 Export PDF
        </button>
      </div>

      <table className="expensesTable">
        <thead>
          <tr>
            <th onClick={() => changeSort("id")}>ID</th>
            <th onClick={() => changeSort("title")}>Title</th>
            <th onClick={() => changeSort("category")}>Category</th>
            <th onClick={() => changeSort("amount")}>Amount</th>
            <th onClick={() => changeSort("date")}>Date</th>
          </tr>
        </thead>

        <tbody>
          {paginatedExpenses.map((e) => (
            <tr key={e.id}>
              <td>{e.id}</td>
              <td>{e.title}</td>
              <td>{e.category}</td>
              <td>₹{e.amount}</td>
              <td>{e.date.split("T")[0]}</td>
            </tr>
          ))}
        </tbody>
      </table>

      {/* Pagination Controls */}
      <div className="pagination">
        <button disabled={page === 1} onClick={() => setPage(page - 1)}>
          ⬅ Prev
        </button>
        <span>
          Page {page} / {totalPages}
        </span>
        <button
          disabled={page === totalPages}
          onClick={() => setPage(page + 1)}
        >
          Next ➡
        </button>
      </div>
    </div>
  );
}
