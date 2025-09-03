import axios from "axios";

const api = axios.create({
  baseURL: "http://localhost:5003", // ✅ sem /api
});

export default api;
