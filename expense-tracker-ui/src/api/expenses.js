import axios from "axios";

const API_URL = "https://localhost:44329/api/Expenses";

// Get all expenses
export const getAllExpenses = () => axios.get(API_URL);

// Get expense by ID
export const getExpenseById = (id) =>
  axios.get(`${API_URL}/${id}`);

// Add new expense
export const addExpense = (expense) =>
  axios.post(API_URL, expense);

// Update expense
export const updateExpense = (id, expense) =>
  axios.put(`${API_URL}/${id}`, expense);

// Delete expense
export const deleteExpense = (id) =>
  axios.delete(`${API_URL}/${id}`);
