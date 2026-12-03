import { DetalheEquipamento } from "./pages/DetalheEquipamento";
import { FormEquipamento } from "./pages/FormEquipamento";
import { ListaEquipamentos } from "./pages/ListaEquipamentos";
import { Login } from "./pages/Login";
import { Sessao } from "./pages/Sessao";
// Roteamento mínimo pelo caminho da URL, sem biblioteca de rotas
export default function App() {
  const caminho = window.location.pathname;
  const detalhe = caminho.match(/^\/equipamentos\/(\d+)$/);
  let pagina;
  if (caminho === "/login") pagina = <Login />;
  else if (caminho === "/sessao") pagina = <Sessao />;
  else if (caminho === "/equipamentos/novo") pagina = <FormEquipamento />;
  else if (detalhe) pagina = <DetalheEquipamento id={detalhe[1]} />;
  else pagina = <ListaEquipamentos />;
  return (
    <main>
      <h1>Gestão de Equipamentos</h1>
      <nav>
        <a href="/">Lista</a> | <a href="/equipamentos/novo">Novo</a> |{" "}
        <a href="/sessao">Sessão</a> | <a href="/login">Login</a>
      </nav>
      {pagina}
    </main>
  );
}
