using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using MinhasFinancas.Application.DTOs;
using MinhasFinancas.Domain.Entities;

namespace MinhasFinancas.API.Tests;

public class PessoasControllerTests : BaseIntegrationTest
{
    public PessoasControllerTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Delete_ExistingPessoaWithTransacoes_ShouldCascadeDeleteTransacoes()
    {
        var pessoaDto = new CreatePessoaDto { Nome = "Pessoa para Deletar", DataNascimento = new DateTime(1990, 1, 1) };
        var pessoaResponse = await _client.PostAsJsonAsync("api/v1.0/pessoas", pessoaDto);
        pessoaResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var pessoa = await pessoaResponse.Content.ReadFromJsonAsync<PessoaDto>();

        var categoriaDto = new CreateCategoriaDto { Descricao = "Categoria Teste", Finalidade = Categoria.EFinalidade.Ambas };
        var categoriaResponse = await _client.PostAsJsonAsync("api/v1.0/categorias", categoriaDto);
        categoriaResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var categoria = await categoriaResponse.Content.ReadFromJsonAsync<CategoriaDto>();

        var transacaoDto = new CreateTransacaoDto
        {
            Descricao = "Transacao Teste",
            Valor = 100,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = categoria!.Id,
            PessoaId = pessoa!.Id,
            Data = DateTime.Now
        };
        var transacaoResponse = await _client.PostAsJsonAsync("api/v1.0/transacoes", transacaoDto);
        transacaoResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var transacao = await transacaoResponse.Content.ReadFromJsonAsync<TransacaoDto>();

        var deleteResponse = await _client.DeleteAsync($"api/v1.0/pessoas/{pessoa.Id}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var getTransacaoResponse = await _client.GetAsync($"api/v1.0/transacoes/{transacao!.Id}");
        getTransacaoResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}