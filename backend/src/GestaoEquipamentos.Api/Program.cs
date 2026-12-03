using System.Text;
using System.Text.Json;
using GestaoEquipamentos.Api.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
var builder = WebApplication.CreateBuilder(args);
// Banco: PostgreSQL quando existe string de conexão (Compose, CI); em memória nos
// capítulos 1 a 3, em que nenhum banco foi instalado (os dados somem ao reiniciar)
var conexao = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(opcoes =>
{
    if (string.IsNullOrEmpty(conexao)) opcoes.UseInMemoryDatabase("gestao");
    else opcoes.UseNpgsql(conexao);
});
// Respostas de validação no formato do contrato de erro (seção 1.5)
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(opcoes =>
    {
        opcoes.InvalidModelStateResponseFactory = contexto =>
        {
            var erros = contexto.ModelState.Where(e => e.Value!.Errors.Count > 0).ToList();
            // JSON malformado: o ModelState traz chaves vazias ou começadas por "$"
            var corpoInvalido = erros.Any(e => e.Key == "" || e.Key.StartsWith('$'));
            var detalhes = corpoInvalido
                ? new[] { new { campo = "corpo", mensagem = "Corpo da requisição inválido." } }
                : erros.Select(e => new
                    {
                        campo = JsonNamingPolicy.CamelCase.ConvertName(e.Key),
                        mensagem = e.Value!.Errors[0].ErrorMessage
                    }).ToArray();
            return new BadRequestObjectResult(new
            {
                status = 400,
                erro = "ValidationError",
                mensagem = "Há campos inválidos na requisição.",
                detalhes
            });
        };
    });
// Health check básico (seção 5.4)
builder.Services.AddHealthChecks();
// Em produção, a origem vem da variável Cors__Origem (Capítulo 5)
var origemProducao = builder.Configuration["Cors:Origem"];
string[] origens = string.IsNullOrEmpty(origemProducao)
    ? ["http://localhost:5173",    // Vite (desenvolvimento)
       "http://localhost:3000"]    // front em container (Capítulo 4)
    : [origemProducao];
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontLocal", policy =>
        policy.WithOrigins(origens)
              .AllowAnyHeader()
              .AllowAnyMethod());
});
// Autenticação por token JWT (seção 3.5)
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opcoes =>
    {
        opcoes.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });
builder.Services.AddAuthorization();
var app = builder.Build();
app.UseCors("FrontLocal");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");
await BancoInicial.PrepararAsync(app.Services, app.Logger);
app.Run();
