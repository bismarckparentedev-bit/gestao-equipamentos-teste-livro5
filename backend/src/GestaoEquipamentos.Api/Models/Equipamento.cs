namespace GestaoEquipamentos.Api.Models;
// Entidade gravada no banco
public class Equipamento
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Setor { get; set; } = "";
    public bool Ativo { get; set; } = true;
    public int HorasOperacao { get; set; }
    public DateTime? UltimaManutencao { get; set; }
    public EquipamentoDto ParaDto() =>
        new(Id, Nome, Setor, Ativo, HorasOperacao, UltimaManutencao);
}
