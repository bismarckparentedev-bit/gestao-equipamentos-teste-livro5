using GestaoEquipamentos.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace GestaoEquipamentos.Api.Data;
public static class BancoInicial
{
    // Cria o esquema e os dados iniciais na partida. Com PostgreSQL, tenta de novo
    // enquanto o banco ainda está subindo; se não conseguir, a API segue de pé
    // (o /health responde) e as rotas que dependem do banco respondem 500.
    public static async Task PrepararAsync(IServiceProvider servicos, ILogger logger)
    {
        for (var tentativa = 1; tentativa <= 10; tentativa++)
        {
            try
            {
                using var escopo = servicos.CreateScope();
                var db = escopo.ServiceProvider.GetRequiredService<AppDbContext>();
                await db.Database.EnsureCreatedAsync();
                if (!await db.Setores.AnyAsync())
                {
                    db.Setores.AddRange(
                        new Setor { Nome = "Usinagem" },
                        new Setor { Nome = "Montagem" });
                    db.Equipamentos.AddRange(
                        new Equipamento
                        {
                            Nome = "Torno CNC", Setor = "Usinagem", HorasOperacao = 1200,
                            UltimaManutencao = new DateTime(2026, 6, 15, 8, 30, 0, DateTimeKind.Utc)
                        },
                        new Equipamento { Nome = "Esteira", Setor = "Montagem", HorasOperacao = 300 });
                    await db.SaveChangesAsync();
                }
                return;
            }
            catch (Exception ex) when (tentativa < 10)
            {
                logger.LogWarning("Banco indisponível (tentativa {Tentativa} de 10): {Mensagem}", tentativa, ex.Message);
                await Task.Delay(TimeSpan.FromSeconds(2));
            }
            catch (Exception ex)
            {
                logger.LogError("Não foi possível preparar o banco: {Mensagem}", ex.Message);
            }
        }
    }
}
