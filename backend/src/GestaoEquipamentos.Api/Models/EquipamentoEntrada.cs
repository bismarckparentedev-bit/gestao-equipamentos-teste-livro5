using System.ComponentModel.DataAnnotations;
namespace GestaoEquipamentos.Api.Models;
// Formato de entrada do POST e do PUT, com as regras de validação
public class EquipamentoEntrada
{
    [Required(ErrorMessage = "O campo 'nome' é obrigatório.")]
    public string Nome { get; set; } = "";
    public string Setor { get; set; } = "";
    public bool Ativo { get; set; } = true;
    [Range(0, int.MaxValue, ErrorMessage = "O campo 'horasOperacao' não pode ser negativo.")]
    public int HorasOperacao { get; set; }
    public DateTime? UltimaManutencao { get; set; }
    public void AplicarEm(Equipamento equipamento)
    {
        equipamento.Nome = Nome.Trim();
        equipamento.Setor = Setor;
        equipamento.Ativo = Ativo;
        equipamento.HorasOperacao = HorasOperacao;
        equipamento.UltimaManutencao = UltimaManutencao?.ToUniversalTime();
    }
}
