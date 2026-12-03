// backend/Tests/EquipamentosIntegrationTests.cs
using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using GestaoEquipamentos.Api.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
public class EquipamentosIntegrationTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    public EquipamentosIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }
    [Fact]
    public async Task Get_Equipamentos_RetornaLista()
    {
        var resposta = await _client.GetAsync("/api/equipamentos");
        resposta.StatusCode.Should().Be(HttpStatusCode.OK);
        var corpo = await resposta.Content.ReadFromJsonAsync<List<EquipamentoDto>>();
        corpo.Should().NotBeNull();
    }
    [Fact]
    public async Task Post_EquipamentoSemNome_Retorna400()
    {
        var resposta = await _client.PostAsJsonAsync("/api/equipamentos",
            new { setor = "Usinagem" });
        resposta.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
