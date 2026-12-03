// src/services/api.js — ponto único de configuração
const API_URL = import.meta.env.VITE_API_URL;
if (!API_URL) {
  throw new Error("VITE_API_URL não definida. Copie .env.example para .env.");
}
export { API_URL };
