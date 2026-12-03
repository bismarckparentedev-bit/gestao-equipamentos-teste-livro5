// src/services/authService.js — login e sessão
import { http } from "./http";
export const authService = {
  async login(usuario, senha) {
    const { token } = await http("/api/auth/login", {
      method: "POST",
      body: JSON.stringify({ usuario, senha }),
    });
    sessionStorage.setItem("token", token);
  },
  logout() {
    sessionStorage.removeItem("token");
  },
  token() {
    return sessionStorage.getItem("token");
  },
};
