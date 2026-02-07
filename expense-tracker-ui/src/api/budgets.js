import axios from "axios";

const API_URL = "https://localhost:44329/api/Budgets";

// Get budget for a specific year
export const getBudgetByYear = (year) =>
  axios.get(`${API_URL}/${year}`);

// Save/Create new budget
export const saveBudget = (budget) =>
  axios.post(API_URL, budget);

// Update existing budget for a specific year
export const updateBudgetByYear = (year, budget) =>
  axios.put(`${API_URL}/${year}`, budget);

// Get all budgets
export const getAllBudgets = () =>
  axios.get(API_URL);
