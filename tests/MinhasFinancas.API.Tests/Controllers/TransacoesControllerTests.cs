using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using MinhasFinancas.Application.DTOs;
using MinhasFinancas.Domain.Entities;

namespace MinhasFinancas.API.Tests;

public class TransacoesControllerTests : BaseIntegrationTest
{
    public TransacoesControllerTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Create_ReceitaForMenorDeIdade_ReturnsBadRequest()
    {
        var categoriaDto = new CreateCategoriaDto { Descricao = "Receita Teste", Finalidade = Categoria.EFinalidade.Receita };
        var categoriaResponse = await _client.PostAsJsonAsync("api/v1.0/categorias", categoriaDto);
        categoriaResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var categoria = await categoriaResponse.Content.ReadFromJsonAsync<CategoriaDto>();

        var pessoaDto = new CreatePessoaDto { Nome = "Menor de Idade", DataNascimento = new DateTime(2010, 1, 1) };
        var pessoaResponse = await _client.PostAsJsonAsync("api/v1.0/pessoas", pessoaDto);
        pessoaResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var pessoa = await pessoaResponse.Content.ReadFromJsonAsync<PessoaDto>();

        var transacaoDto = new CreateTransacaoDto
        {
            Descricao = "Receita Inválida",
            Valor = 100,
            Tipo = Transacao.ETipo.Receita,
            CategoriaId = categoria!.Id,
            PessoaId = pessoa!.Id,
            Data = DateTime.Now
        };

        var response = await _client.PostAsJsonAsync("api/v1.0/transacoes", transacaoDto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Create_DespesaInReceitaCategory_ReturnsBadRequest()
    {
        var categoriaDto = new CreateCategoriaDto { Descricao = "Receita Teste", Finalidade = Categoria.EFinalidade.Receita };
        var categoriaResponse = await _client.PostAsJsonAsync("api/v1.0/categorias", categoriaDto);
        categoriaResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var categoria = await categoriaResponse.Content.ReadFromJsonAsync<CategoriaDto>();

        var pessoaDto = new CreatePessoaDto { Nome = "Pessoa Maior", DataNascimento = new DateTime(1990, 1, 1) };
        var pessoaResponse = await _client.PostAsJsonAsync("api/v1.0/pessoas", pessoaDto);
        pessoaResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var pessoa = await pessoaResponse.Content.ReadFromJsonAsync<PessoaDto>();

        var transacaoDto = new CreateTransacaoDto
        {
            Descricao = "Despesa Inválida",
            Valor = 100,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = categoria!.Id,
            PessoaId = pessoa!.Id,
            Data = DateTime.Now
        };

        var response = await _client.PostAsJsonAsync("api/v1.0/transacoes", transacaoDto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}