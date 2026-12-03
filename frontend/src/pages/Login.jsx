import { useState } from "react";
import { authService } from "../services/authService";
export function Login() {
  const [usuario, setUsuario] = useState("");
  const [senha, setSenha] = useState("");
  const [erro, setErro] = useState(null);
  async function entrar(evento) {
    evento.preventDefault();
    setErro(null);
    try {
      await authService.login(usuario, senha);
      window.location.href = "/sessao";
    } catch (e) {
      setErro(e.mensagem);
    }
  }
  return (
    <form onSubmit={entrar}>
      <label>
        Usuário
        <input value={usuario} onChange={(e) => setUsuario(e.target.value)} />
      </label>
      <label>
        Senha
        <input type="password" value={senha} onChange={(e) => setSenha(e.target.value)} />
      </label>
      <button type="submit">Entrar</button>
      {erro && <p role="alert">{erro}</p>}
    </form>
  );
}
