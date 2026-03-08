using FluentAssertions;
using MinhasFinancas.Application.DTOs;
using MinhasFinancas.Application.Services;
using MinhasFinancas.Domain.Entities;
using MinhasFinancas.Domain.Interfaces;
using MinhasFinancas.Domain.ValueObjects;
using Moq;

namespace MinhasFinancas.UnitTests;

public class PessoaServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IPessoaRepository> _pessoaRepositoryMock;
    private readonly PessoaService _service;

    public PessoaServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _pessoaRepositoryMock = new Mock<IPessoaRepository>();
        _unitOfWorkMock.Setup(u => u.Pessoas).Returns(_pessoaRepositoryMock.Object);
        _service = new PessoaService(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnPagedResult()
    {
        var pessoas = new List<Pessoa>
        {
            new Pessoa { Id = Guid.NewGuid(), Nome = "Pessoa 1", DataNascimento = new DateTime(1990, 1, 1) },
            new Pessoa { Id = Guid.NewGuid(), Nome = "Pessoa 2", DataNascimento = new DateTime(1985, 5, 5) }
        };
        var pagedResult = new PagedResult<PessoaDto>
        {
            Items = pessoas.Select(p => new PessoaDto { Id = p.Id, Nome = p.Nome, DataNascimento = p.DataNascimento, Idade = p.Idade }).ToList(),
            TotalCount = 2,
            Page = 1,
            PageSize = 20
        };
        _pessoaRepositoryMock.Setup(r => r.GetPagedAsync(It.IsAny<PagedRequest>(), It.IsAny<ISpecification<Pessoa, PessoaDto>>()))
            .ReturnsAsync(pagedResult);

        var result = await _service.GetAllAsync();

        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ShouldReturnPessoaDto()
    {
        var id = Guid.NewGuid();
        var pessoa = new Pessoa { Id = id, Nome = "Test Pessoa", DataNascimento = new DateTime(1990, 1, 1) };
        _pessoaRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(pessoa);

        var result = await _service.GetByIdAsync(id);

        result.Should().NotBeNull();
        result!.Id.Should().Be(id);
        result.Nome.Should().Be("Test Pessoa");
        result.Idade.Should().Be(pessoa.Idade);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ShouldReturnNull()
    {
        var id = Guid.NewGuid();
        _pessoaRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Pessoa?)null);

        var result = await _service.GetByIdAsync(id);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_ValidDto_ShouldReturnPessoaDto()
    {
        var dto = new CreatePessoaDto { Nome = "New Pessoa", DataNascimento = new DateTime(1990, 1, 1) };
        _pessoaRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Pessoa>())).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        var result = await _service.CreateAsync(dto);

        result.Should().NotBeNull();
        result.Nome.Should().Be(dto.Nome);
        result.DataNascimento.Should().Be(dto.DataNascimento);
        result.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task UpdateAsync_ExistingId_ShouldUpdatePessoa()
    {
        var id = Guid.NewGuid();
        var pessoa = new Pessoa { Id = id, Nome = "Old Name", DataNascimento = new DateTime(1990, 1, 1) };
        var dto = new UpdatePessoaDto { Nome = "Updated Name", DataNascimento = new DateTime(1985, 5, 5) };
        _pessoaRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(pessoa);
        _pessoaRepositoryMock.Setup(r => r.UpdateAsync(pessoa)).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        await _service.UpdateAsync(id, dto);

        pessoa.Nome.Should().Be(dto.Nome);
        pessoa.DataNascimento.Should().Be(dto.DataNascimento);
        _pessoaRepositoryMock.Verify(r => r.UpdateAsync(pessoa), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingId_ShouldThrowKeyNotFoundException()
    {
        var id = Guid.NewGuid();
        var dto = new UpdatePessoaDto { Nome = "Updated Name", DataNascimento = new DateTime(1985, 5, 5) };
        _pessoaRepositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Pessoa?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.UpdateAsync(id, dto));
    }

    [Fact]
    public async Task DeleteAsync_ExistingId_ShouldDeletePessoa()
    {
        var id = Guid.NewGuid();
        _pessoaRepositoryMock.Setup(r => r.DeleteAsync(id)).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        await _service.DeleteAsync(id);

        _pessoaRepositoryMock.Verify(r => r.DeleteAsync(id), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
}