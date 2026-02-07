import { useEffect, useState } from "react";
import { getAllExpenses, deleteExpense } from "../api/expenses";
import { Link } from "react-router-dom";
import Loader from "../components/Loader";

export default function AllExpenses() {
  const [expenses, setExpenses] = useState([]);
  const [filtered, setFiltered] = useState([]);
  const [search, setSearch] = useState("");
  const [loading, setLoading] = useState(true);

  /* SORTING */
  const [sortConfig, setSortConfig] = useState({
    key: "",
    direction: "asc",
  });

  /* PAGINATION */
  const [page, setPage] = useState(1);
  const pageSize = 10;

  useEffect(() => {
    loadData();
  }, []);

  const loadData = () => {
    setLoading(true);
    getAllExpenses()
      .then((res) => {
        const data = res.data || [];
        setExpenses(data);
        setFiltered(data);
      })
      .finally(() => setLoading(false));
  };

  /* DELETE */
  const handleDelete = async (id) => {
    if (!window.confirm("Delete this expense?")) return;
    await deleteExpense(id);
    loadData();
  };

  /* SEARCH */
  const handleSearch = (text) => {
    setSearch(text);
    const result = expenses.filter(
      (e) =>
        e.title.toLowerCase().includes(text.toLowerCase()) ||
        e.category.toLowerCase().includes(text.toLowerCase()) ||
        String(e.amount).includes(text)
    );
    setFiltered(result);
    setPage(1);
  };

  /* SORT */
  const handleSort = (key) => {
    let direction = "asc";
    if (sortConfig.key === key && sortConfig.direction === "asc") {
      direction = "desc";
    }

    setSortConfig({ key, direction });

    const sorted = [...filtered].sort((a, b) => {
      let x = a[key];
      let y = b[key];

      if (key === "amount") {
        x = Number(x);
        y = Number(y);
      }
      if (key === "date") {
        x = new Date(x);
        y = new Date(y);
      }

      if (x < y) return direction === "asc" ? -1 : 1;
      if (x > y) return direction === "asc" ? 1 : -1;
      return 0;
    });

    setFiltered(sorted);
  };

  const sortIcon = (key) => {
    if (sortConfig.key !== key) return "↕";
    return sortConfig.direction === "asc" ? "▲" : "▼";
  };

  /* PAGINATION */
  const paginated = filtered.slice((page - 1) * pageSize, page * pageSize);
  const totalPages = Math.ceil(filtered.length / pageSize);

  if (loading) return <Loader />;

  return (
    <div
      className="fade"
      style={{
        width: "100%",
        paddingLeft: "20px",   // ✅ LEFT SPACE ADDED
        paddingRight: "10px",
      }}
    >
      <h1 style={{ marginBottom: 24 }}>All Expenses</h1>

      {/* SEARCH */}
      <div style={{ marginBottom: 20, maxWidth: 420 }}>
        <input
          type="text"
          className="searchBox"
          placeholder="Search title / category / amount..."
          value={search}
          onChange={(e) => handleSearch(e.target.value)}
        />
      </div>

      {/* TABLE */}
      <div className="card tableCard" style={{ width: "100%", padding: 0 }}>
        <table
          className="expensesTable"
          style={{
            width: "100%",
            borderCollapse: "separate",
            borderSpacing: "0 10px",
          }}
        >
          <thead>
            <tr>
              <th onClick={() => handleSort("id")}>ID {sortIcon("id")}</th>
              <th onClick={() => handleSort("title")}>Title {sortIcon("title")}</th>
              <th onClick={() => handleSort("category")}>Category {sortIcon("category")}</th>
              <th onClick={() => handleSort("amount")}>Amount {sortIcon("amount")}</th>
              <th onClick={() => handleSort("date")}>Date {sortIcon("date")}</th>
              <th style={{ textAlign: "center" }}>Actions</th>
            </tr>
          </thead>

          <tbody>
            {paginated.map((e) => (
              <tr
                key={e.id}
                style={{
                  background: "#fff",
                  borderRadius: 10,
                  boxShadow: "0 2px 6px rgba(0,0,0,0.05)",
                }}
              >
                <td>{e.id}</td>
                <td>{e.title}</td>
                <td>{e.category}</td>
                <td>₹{Number(e.amount).toLocaleString()}</td>
                <td>{new Date(e.date).toLocaleDateString()}</td>

                {/* ACTIONS */}
                <td style={{ textAlign: "center" }}>
                  <div
                    style={{
                      display: "flex",
                      justifyContent: "center",
                      gap: "14px",        // ✅ BUTTON GAP
                    }}
                  >
                    <Link
                      to={`/edit/${e.id}`}
                      className="editBtn"
                      style={{ padding: "6px 14px" }}
                    >
                      Edit
                    </Link>

                    <button
                      className="deleteBtn"
                      onClick={() => handleDelete(e.id)}
                      style={{ padding: "6px 14px"
                       }}
                    >
                      Delete
                    </button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {/* PAGINATION */}
      <div style={{ textAlign: "center", marginTop: 30 }}>
        <button
          className="pageBtn"
          disabled={page === 1}
          onClick={() => setPage(page - 1)}
        >
          ◀ Prev
        </button>

        <span style={{ margin: "0 20px", fontWeight: 500 }}>
          Page {page} of {totalPages}
        </span>

        <button
          className="pageBtn"
          disabled={page === totalPages}
          onClick={() => setPage(page + 1)}
        >
          Next ▶
        </button>
      </div>
    </div>
  );
}
