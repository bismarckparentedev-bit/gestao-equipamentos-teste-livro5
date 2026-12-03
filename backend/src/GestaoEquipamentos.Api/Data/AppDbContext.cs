using GestaoEquipamentos.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace GestaoEquipamentos.Api.Data;
public class AppDbContext(DbContextOptions<AppDbContext> opcoes) : DbContext(opcoes)
{
    public DbSet<Equipamento> Equipamentos => Set<Equipamento>();
    public DbSet<Setor> Setores => Set<Setor>();
}
