using FluentAssertions;
using MinhasFinancas.Application.DTOs;
using MinhasFinancas.Application.Services;
using MinhasFinancas.Domain.Entities;
using MinhasFinancas.Domain.Interfaces;
using MinhasFinancas.Domain.ValueObjects;
using Moq;

namespace MinhasFinancas.UnitTests;

public class CategoriaServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ICategoriaRepository> _categoriaRepositoryMock;
    private readonly CategoriaService _service;

    public CategoriaServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _categoriaRepositoryMock = new Mock<ICategoriaRepository>();
        _unitOfWorkMock.Setup(u => u.Categorias).Returns(_categoriaRepositoryMock.Object);
        _service = new CategoriaService(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnPagedResult()
    {
        var categorias = new List<Categoria>
        {
            new Categoria { Id = Guid.NewGuid(), Descricao = "Categoria 1", Finalidade = Categoria.EFinalidade.Despesa },
            new Categoria { Id = Guid.NewGuid(), Descricao = "Categoria 2", Finalidade = Categoria.EFinalidade.Receita }
        };
        var pagedResult = new PagedResult<CategoriaDto>
        {
            Items = categorias.Select(c => new CategoriaDto { Id = c.Id, Descricao = c.Descricao, Finalidade = c.Finalidade }).ToList(),
            TotalCount = 2,
            Page = 1,
            PageSize = 20
        };
        _categoriaRepositoryMock.Setup(r => r.GetPagedAsync(It.IsAny<PagedRequest>(), It.IsAny<ISpecification<Categoria, CategoriaDto>>()))
            .ReturnsAsync(pagedResult);

        var result = await _service.GetAllAsync();

        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ShouldReturnCategoriaDto()
    {
        var id = Guid.NewGuid();
        var categoria = new Categoria { Id = id, Descricao = "Test Categoria", Finalidade = Categoria.EFinalidade.Despesa };
        _categoriaRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(categoria);

        var result = await _service.GetByIdAsync(id);

        result.Should().NotBeNull();
        result!.Id.Should().Be(id);
        result.Descricao.Should().Be("Test Categoria");
        result.Finalidade.Should().Be(Categoria.EFinalidade.Despesa);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ShouldReturnNull()
    {
        var id = Guid.NewGuid();
        _categoriaRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Categoria?)null);

        var result = await _service.GetByIdAsync(id);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_ValidDto_ShouldReturnCategoriaDto()
    {
        var dto = new CreateCategoriaDto { Descricao = "New Categoria", Finalidade = Categoria.EFinalidade.Ambas };
        _categoriaRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Categoria>())).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        var result = await _service.CreateAsync(dto);

        result.Should().NotBeNull();
        result.Descricao.Should().Be(dto.Descricao);
        result.Finalidade.Should().Be(dto.Finalidade);
        result.Id.Should().NotBeEmpty();
        _categoriaRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Categoria>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_NullDto_ShouldThrowArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _service.CreateAsync(null!));
    }
}