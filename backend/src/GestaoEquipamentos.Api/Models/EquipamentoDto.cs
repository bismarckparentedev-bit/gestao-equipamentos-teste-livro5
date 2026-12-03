namespace GestaoEquipamentos.Api.Models;
// Formato de saída: é o JSON do contrato da seção 1.4
public record EquipamentoDto(
    int Id,
    string Nome,
    string Setor,
    bool Ativo,
    int HorasOperacao,
    DateTime? UltimaManutencao);
