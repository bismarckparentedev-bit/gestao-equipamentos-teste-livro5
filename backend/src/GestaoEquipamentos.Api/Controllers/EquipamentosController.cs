using GestaoEquipamentos.Api.Data;
using GestaoEquipamentos.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace GestaoEquipamentos.Api.Controllers;
[ApiController]
[Route("api/equipamentos")]
public class EquipamentosController(AppDbContext db) : ControllerBase
{
    private const string MensagemNaoEncontrado = "Equipamento não encontrado.";
    private const string MensagemDuplicado = "Já existe equipamento com esse nome.";
    [HttpGet]
    public async Task<ActionResult<List<EquipamentoDto>>> Listar([FromQuery] bool? ativo)
    {
        var consulta = db.Equipamentos.AsQueryable();
        if (ativo is not null) consulta = consulta.Where(e => e.Ativo == ativo);
        var itens = await consulta.OrderBy(e => e.Id).ToListAsync();
        return itens.Select(e => e.ParaDto()).ToList();
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Buscar(int id)
    {
        var equipamento = await db.Equipamentos.FindAsync(id);
        return equipamento is null
            ? Erros.De(404, "NotFound", MensagemNaoEncontrado)
            : Ok(equipamento.ParaDto());
    }
    [HttpPost]
    public async Task<IActionResult> Criar(EquipamentoEntrada entrada)
    {
        var nome = entrada.Nome.Trim();
        if (await db.Equipamentos.AnyAsync(e => e.Nome == nome))
            return Erros.De(409, "Conflict", MensagemDuplicado);
        var equipamento = new Equipamento();
        entrada.AplicarEm(equipamento);
        db.Equipamentos.Add(equipamento);
        await db.SaveChangesAsync();
        return Created($"/api/equipamentos/{equipamento.Id}", equipamento.ParaDto());
    }
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, EquipamentoEntrada entrada)
    {
        var equipamento = await db.Equipamentos.FindAsync(id);
        if (equipamento is null)
            return Erros.De(404, "NotFound", MensagemNaoEncontrado);
        var nome = entrada.Nome.Trim();
        if (await db.Equipamentos.AnyAsync(e => e.Nome == nome && e.Id != id))
            return Erros.De(409, "Conflict", MensagemDuplicado);
        entrada.AplicarEm(equipamento);
        await db.SaveChangesAsync();
        return Ok(equipamento.ParaDto());
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int id)
    {
        var equipamento = await db.Equipamentos.FindAsync(id);
        if (equipamento is null)
            return Erros.De(404, "NotFound", MensagemNaoEncontrado);
        db.Equipamentos.Remove(equipamento);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
