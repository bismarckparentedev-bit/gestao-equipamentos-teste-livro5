using System.Security.Claims;
using System.Text;
using GestaoEquipamentos.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
namespace GestaoEquipamentos.Api.Controllers;
[ApiController]
public class AuthController(IConfiguration configuracao) : ControllerBase
{
    [HttpPost("api/auth/login")]
    public IActionResult Login(LoginRequest pedido)
    {
        if (pedido.Usuario != configuracao["Auth:Usuario"] || pedido.Senha != configuracao["Auth:Senha"])
            return Erros.De(401, "Unauthorized", "Usuário ou senha inválidos.");
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuracao["Jwt:Key"]!));
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([new Claim(ClaimTypes.Name, pedido.Usuario)]),
            Expires = DateTime.UtcNow.AddHours(1),
            SigningCredentials = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256)
        });
        return Ok(new { token });
    }
    // Rota protegida: sem um token válido no cabeçalho Authorization, responde 401
    [Authorize]
    [HttpGet("api/protegido")]
    public IActionResult Protegido() => Ok(new { usuario = User.Identity?.Name });
}
