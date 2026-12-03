using Microsoft.AspNetCore.Mvc;
namespace GestaoEquipamentos.Api;
// Respostas de erro no formato do contrato da seção 1.5 (sem a lista de detalhes)
public static class Erros
{
    public static ObjectResult De(int status, string erro, string mensagem) =>
        new(new { status, erro, mensagem }) { StatusCode = status };
}
