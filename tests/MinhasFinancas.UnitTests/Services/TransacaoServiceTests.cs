using FluentAssertions;
using MinhasFinancas.Application.DTOs;
using MinhasFinancas.Application.Services;
using MinhasFinancas.Domain.Entities;
using MinhasFinancas.Domain.Interfaces;
using MinhasFinancas.Domain.ValueObjects;
using Moq;

namespace MinhasFinancas.UnitTests;

public class TransacaoServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ITransacaoRepository> _transacaoRepositoryMock;
    private readonly Mock<ICategoriaRepository> _categoriaRepositoryMock;
    private readonly Mock<IPessoaRepository> _pessoaRepositoryMock;
    private readonly TransacaoService _service;

    public TransacaoServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _transacaoRepositoryMock = new Mock<ITransacaoRepository>();
        _categoriaRepositoryMock = new Mock<ICategoriaRepository>();
        _pessoaRepositoryMock = new Mock<IPessoaRepository>();

        _unitOfWorkMock.Setup(u => u.Transacoes).Returns(_transacaoRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Categorias).Returns(_categoriaRepositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.Pessoas).Returns(_pessoaRepositoryMock.Object);

        _service = new TransacaoService(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ValidData_ShouldCreateTransacao()
    {
        var categoria = new Categoria { Id = Guid.NewGuid(), Descricao = "Categoria Teste", Finalidade = Categoria.EFinalidade.Ambas };
        var pessoa = new Pessoa { Id = Guid.NewGuid(), Nome = "Pessoa Teste", DataNascimento = new DateTime(1990, 1, 1) };
        var dto = new CreateTransacaoDto
        {
            Descricao = "Transacao Teste",
            Valor = 100,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = categoria.Id,
            PessoaId = pessoa.Id,
            Data = DateTime.Now
        };

        _categoriaRepositoryMock.Setup(r => r.GetByIdAsync(categoria.Id)).ReturnsAsync(categoria);
        _pessoaRepositoryMock.Setup(r => r.GetByIdAsync(pessoa.Id)).ReturnsAsync(pessoa);
        _transacaoRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Transacao>())).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        var result = await _service.CreateAsync(dto);

        result.Should().NotBeNull();
        result.Descricao.Should().Be(dto.Descricao);
        result.Valor.Should().Be(dto.Valor);
        result.Tipo.Should().Be(dto.Tipo);
    }

    [Fact]
    public async Task CreateAsync_CategoriaNotFound_ShouldThrowArgumentException()
    {
        var dto = new CreateTransacaoDto
        {
            Descricao = "Transacao Teste",
            Valor = 100,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = Guid.NewGuid(),
            PessoaId = Guid.NewGuid(),
            Data = DateTime.Now
        };

        _categoriaRepositoryMock.Setup(r => r.GetByIdAsync(dto.CategoriaId)).ReturnsAsync((Categoria?)null);

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_PessoaNotFound_ShouldThrowArgumentException()
    {
        var categoria = new Categoria { Id = Guid.NewGuid(), Descricao = "Categoria Teste", Finalidade = Categoria.EFinalidade.Ambas };
        var dto = new CreateTransacaoDto
        {
            Descricao = "Transacao Teste",
            Valor = 100,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = categoria.Id,
            PessoaId = Guid.NewGuid(),
            Data = DateTime.Now
        };

        _categoriaRepositoryMock.Setup(r => r.GetByIdAsync(categoria.Id)).ReturnsAsync(categoria);
        _pessoaRepositoryMock.Setup(r => r.GetByIdAsync(dto.PessoaId)).ReturnsAsync((Pessoa?)null);

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_ReceitaForMenorDeIdade_ShouldThrowInvalidOperationException()
    {
        var categoria = new Categoria { Id = Guid.NewGuid(), Descricao = "Categoria Receita", Finalidade = Categoria.EFinalidade.Receita };
        var pessoa = new Pessoa { Id = Guid.NewGuid(), Nome = "Menor", DataNascimento = new DateTime(2010, 1, 1) };
        var dto = new CreateTransacaoDto
        {
            Descricao = "Receita Teste",
            Valor = 100,
            Tipo = Transacao.ETipo.Receita,
            CategoriaId = categoria.Id,
            PessoaId = pessoa.Id,
            Data = DateTime.Now
        };

        _categoriaRepositoryMock.Setup(r => r.GetByIdAsync(categoria.Id)).ReturnsAsync(categoria);
        _pessoaRepositoryMock.Setup(r => r.GetByIdAsync(pessoa.Id)).ReturnsAsync(pessoa);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(dto));
        Assert.Equal("Menores de 18 anos não podem registrar receitas.", exception.Message);
    }

    [Fact]
    public async Task CreateAsync_DespesaInReceitaCategory_ShouldThrowInvalidOperationException()
    {
        var categoria = new Categoria { Id = Guid.NewGuid(), Descricao = "Categoria Receita", Finalidade = Categoria.EFinalidade.Receita };
        var pessoa = new Pessoa { Id = Guid.NewGuid(), Nome = "Pessoa Teste", DataNascimento = new DateTime(1990, 1, 1) };
        var dto = new CreateTransacaoDto
        {
            Descricao = "Despesa Teste",
            Valor = 100,
            Tipo = Transacao.ETipo.Despesa,
            CategoriaId = categoria.Id,
            PessoaId = pessoa.Id,
            Data = DateTime.Now
        };

        _categoriaRepositoryMock.Setup(r => r.GetByIdAsync(categoria.Id)).ReturnsAsync(categoria);
        _pessoaRepositoryMock.Setup(r => r.GetByIdAsync(pessoa.Id)).ReturnsAsync(pessoa);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(dto));
        Assert.Equal("Não é possível registrar despesa em categoria de receita.", exception.Message);
    }

    [Fact]
    public async Task CreateAsync_ReceitaInDespesaCategory_ShouldThrowInvalidOperationException()
    {
        var categoria = new Categoria { Id = Guid.NewGuid(), Descricao = "Categoria Despesa", Finalidade = Categoria.EFinalidade.Despesa };
        var pessoa = new Pessoa { Id = Guid.NewGuid(), Nome = "Pessoa Teste", DataNascimento = new DateTime(1990, 1, 1) };
        var dto = new CreateTransacaoDto
        {
            Descricao = "Receita Teste",
            Valor = 100,
            Tipo = Transacao.ETipo.Receita,
            CategoriaId = categoria.Id,
            PessoaId = pessoa.Id,
            Data = DateTime.Now
        };

        _categoriaRepositoryMock.Setup(r => r.GetByIdAsync(categoria.Id)).ReturnsAsync(categoria);
        _pessoaRepositoryMock.Setup(r => r.GetByIdAsync(pessoa.Id)).ReturnsAsync(pessoa);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(dto));
        Assert.Equal("Não é possível registrar receita em categoria de despesa.", exception.Message);
    }
}