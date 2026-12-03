// src/pages/ListaEquipamentos.jsx — os quatro estados
import { useEffect, useState } from "react";
import { equipamentosService } from "../services/equipamentosService";
export function ListaEquipamentos() {
  const [equipamentos, setEquipamentos] = useState([]);
  const [carregando, setCarregando] = useState(true);
  const [erro, setErro] = useState(null);
  useEffect(() => {
    equipamentosService
      .listar()
      .then(setEquipamentos)
      .catch((e) => setErro(e.mensagem ?? "Não foi possível conectar à API."))
      .finally(() => setCarregando(false));
  }, []);
  if (carregando) return <p>Carregando equipamentos...</p>;
  if (erro) return <p role="alert">Falha ao carregar: {erro}</p>;
  if (equipamentos.length === 0) return <p>Nenhum equipamento cadastrado.</p>;
  return (
    <ul>
      {equipamentos.map((e) => (
        <li key={e.id}>{e.nome} — {e.setor}</li>
      ))}
    </ul>
  );
}
