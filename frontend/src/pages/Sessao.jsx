import { useEffect, useState } from "react";
import { http } from "../services/http";
import { authService } from "../services/authService";
// Página protegida: chama /api/protegido; sem token válido, o http.js leva ao /login
export function Sessao() {
  const [usuario, setUsuario] = useState(null);
  useEffect(() => {
    http("/api/protegido")
      .then((corpo) => setUsuario(corpo.usuario))
      .catch(() => {});
  }, []);
  function sair() {
    authService.logout();
    window.location.href = "/login";
  }
  return (
    <section>
      <p>{usuario ? `Sessão ativa para ${usuario}.` : "Verificando sessão..."}</p>
      <button onClick={sair}>Sair</button>
    </section>
  );
}
