using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using MinhasFinancas.Application.DTOs;
using MinhasFinancas.Domain.Entities;
using MinhasFinancas.Domain.ValueObjects;

namespace MinhasFinancas.API.Tests;

public class CategoriasControllerTests : BaseIntegrationTest
{
    public CategoriasControllerTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithCategories()
    {
        var createDto = new CreateCategoriaDto
        {
            Descricao = "Test Category",
            Finalidade = Categoria.EFinalidade.Despesa
        };

        var createResponse = await _client.PostAsJsonAsync("api/v1.0/categorias", createDto);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var response = await _client.GetAsync("api/v1.0/categorias");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PagedResult<CategoriaDto>>();
        result.Should().NotBeNull();
        result!.Items.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsOkWithCategory()
    {
        var createDto = new CreateCategoriaDto
        {
            Descricao = "Test Category for GetById",
            Finalidade = Categoria.EFinalidade.Receita
        };

        var createResponse = await _client.PostAsJsonAsync("api/v1.0/categorias", createDto);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdCategory = await createResponse.Content.ReadFromJsonAsync<CategoriaDto>();

        var response = await _client.GetAsync($"api/v1.0/categorias/{createdCategory!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<CategoriaDto>();
        result.Should().NotBeNull();
        result!.Descricao.Should().Be(createDto.Descricao);
        result.Finalidade.Should().Be(createDto.Finalidade);
    }

    [Fact]
    public async Task GetById_NonExistingId_ReturnsNotFound()
    {
        var response = await _client.GetAsync($"api/v1.0/categorias/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Create_ValidDto_ReturnsCreatedWithCategory()
    {
        var createDto = new CreateCategoriaDto
        {
            Descricao = "New Test Category",
            Finalidade = Categoria.EFinalidade.Ambas
        };

        var response = await _client.PostAsJsonAsync("api/v1.0/categorias", createDto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var result = await response.Content.ReadFromJsonAsync<CategoriaDto>();
        result.Should().NotBeNull();
        result!.Descricao.Should().Be(createDto.Descricao);
        result.Finalidade.Should().Be(createDto.Finalidade);
        result.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Create_InvalidDto_ReturnsBadRequest()
    {
        var createDto = new CreateCategoriaDto
        {
            Descricao = "",
            Finalidade = Categoria.EFinalidade.Despesa
        };

        var response = await _client.PostAsJsonAsync("api/v1.0/categorias", createDto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}