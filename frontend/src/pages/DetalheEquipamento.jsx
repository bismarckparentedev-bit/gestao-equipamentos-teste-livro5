import { useEffect, useState } from "react";
import { equipamentosService } from "../services/equipamentosService";
// Detalhe de um equipamento: acessado em /equipamentos/1, /equipamentos/2 etc.
export function DetalheEquipamento({ id }) {
  const [equipamento, setEquipamento] = useState(null);
  const [carregando, setCarregando] = useState(true);
  const [erro, setErro] = useState(null);
  useEffect(() => {
    equipamentosService
      .buscar(id)
      .then(setEquipamento)
      .catch((e) => setErro(e.mensagem ?? "Não foi possível conectar à API."))
      .finally(() => setCarregando(false));
  }, [id]);
  if (carregando) return <p>Carregando equipamento...</p>;
  if (erro) return <p role="alert">Falha ao carregar: {erro}</p>;
  return (
    <dl>
      <dt>Nome</dt>
      <dd>{equipamento.nome}</dd>
      <dt>Setor</dt>
      <dd>{equipamento.setor}</dd>
      <dt>Horas de operação</dt>
      <dd>{equipamento.horasOperacao}</dd>
    </dl>
  );
}
