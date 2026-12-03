import { useState } from "react";
import { salvarEquipamento } from "../services/salvarEquipamento";
// Formulário mínimo de cadastro: usa salvarEquipamento (seção 3.4)
export function FormEquipamento() {
  const [dados, setDados] = useState({ nome: "", setor: "", horasOperacao: 0 });
  const [enviando, setEnviando] = useState(false);
  const [resultado, setResultado] = useState(null);
  function alterar(campo, valor) {
    setDados((anterior) => ({ ...anterior, [campo]: valor }));
  }
  async function enviar(evento) {
    evento.preventDefault();
    setEnviando(true);
    const retorno = await salvarEquipamento({
      ...dados,
      horasOperacao: Number(dados.horasOperacao),
    });
    setResultado(retorno);
    setEnviando(false);
  }
  return (
    <form onSubmit={enviar}>
      <label>
        Nome
        <input value={dados.nome} onChange={(e) => alterar("nome", e.target.value)} />
      </label>
      {resultado?.erros?.nome && <p role="alert">{resultado.erros.nome}</p>}
      <label>
        Setor
        <input value={dados.setor} onChange={(e) => alterar("setor", e.target.value)} />
      </label>
      <label>
        Horas de operação
        <input
          type="number"
          value={dados.horasOperacao}
          onChange={(e) => alterar("horasOperacao", e.target.value)}
        />
      </label>
      {resultado?.erros?.horasOperacao && <p role="alert">{resultado.erros.horasOperacao}</p>}
      <button type="submit" disabled={enviando}>
        {enviando ? "Enviando..." : "Salvar"}
      </button>
      {resultado?.mensagem && <p role="alert">{resultado.mensagem}</p>}
      {resultado?.ok && <p>Equipamento criado com o id {resultado.criado.id}.</p>}
    </form>
  );
}
