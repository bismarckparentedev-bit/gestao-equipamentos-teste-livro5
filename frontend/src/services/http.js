// src/services/http.js — versão final, com token e tratamento do 401
import { API_URL } from "./api";
export class ApiError extends Error {
  constructor(status, mensagem, detalhes) {
    super(mensagem);
    this.name = "ApiError";
    this.status = status;
    this.mensagem = mensagem;
    this.detalhes = detalhes;
  }
}
export async function http(caminho, opcoes = {}) {
  // Token lido direto do sessionStorage (mesma chave do authService),
  // o que evita a importação circular entre http.js e authService.js
  const token = sessionStorage.getItem("token");
  const headers = { "Content-Type": "application/json", ...opcoes.headers };
  if (token) {
    headers.Authorization = `Bearer ${token}`;
  }
  let resposta;
  try {
    resposta = await fetch(`${API_URL}${caminho}`, { ...opcoes, headers });
  } catch {
    // API fora do ar ou rede indisponível: o fetch rejeita com TypeError
    throw new ApiError(0, "Não foi possível conectar à API.");
  }
  // 401 em rota protegida: sessão inválida ou expirada, volta ao login.
  // No próprio login, o 401 indica senha errada e segue como erro comum.
  if (resposta.status === 401 && caminho !== "/api/auth/login") {
    sessionStorage.removeItem("token");
    window.location.href = "/login";
  }
  if (!resposta.ok) {
    const corpo = await resposta.json().catch(() => null);
    throw new ApiError(
      resposta.status,
      corpo?.mensagem ?? "Erro inesperado na comunicação com a API.",
      corpo?.detalhes,
    );
  }
  return resposta.status === 204 ? null : resposta.json();
}
