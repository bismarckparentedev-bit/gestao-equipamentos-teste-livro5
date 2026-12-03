// src/services/salvarEquipamento.js — envio com validação local e tratamento por status
import { equipamentosService } from "./equipamentosService";
export async function salvarEquipamento(dados) {
  if (!dados.nome?.trim()) {
    return { ok: false, erros: { nome: "Informe o nome do equipamento." } };
  }
  try {
    const criado = await equipamentosService.criar(dados);
    return { ok: true, criado };
  } catch (erro) {
    if (erro.status === 400) {
      // detalhes chega como lista [{ campo, mensagem }]; a tela usa um mapa campo -> mensagem
      const erros = Object.fromEntries(
        (erro.detalhes ?? []).map((d) => [d.campo, d.mensagem])
      );
      return { ok: false, erros, mensagem: erro.mensagem };
    }
    if (erro.status === 409) {
      return { ok: false, mensagem: "Já existe equipamento com esse nome." };
    }
    return { ok: false, mensagem: "Erro inesperado. Tente novamente." };
  }
}
