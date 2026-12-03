using GestaoEquipamentos.Api.Data;
using GestaoEquipamentos.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace GestaoEquipamentos.Api.Controllers;
[ApiController]
[Route("api/setores")]
public class SetoresController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Setor>>> Listar() =>
        await db.Setores.OrderBy(s => s.Id).ToListAsync();
}
