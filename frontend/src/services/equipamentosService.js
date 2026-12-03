// src/services/equipamentosService.js — serviço por entidade
import { http } from "./http";
export const equipamentosService = {
  listar: () => http("/api/equipamentos"),
  buscar: (id) => http(`/api/equipamentos/${id}`),
  criar: (dados) => http("/api/equipamentos", {
    method: "POST",
    body: JSON.stringify(dados),
  }),
  atualizar: (id, dados) => http(`/api/equipamentos/${id}`, {
    method: "PUT",
    body: JSON.stringify(dados),
  }),
  remover: (id) => http(`/api/equipamentos/${id}`, { method: "DELETE" }),
};
