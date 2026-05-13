using MinhasVenda.Application.Interfaces;
using MinhasVenda.Application.ViewModels;
using MinhasVenda.Domain.Entities;
using MinhasVenda.Domain.Interfaces;

namespace MinhasVenda.Application.Services;

public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _produtoRepository;

    public ProdutoService(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<List<ProdutoViewModel>> ObterTodosAsync()
    {
        var produtos = await _produtoRepository.ObterTodosAsync();
        return produtos.Select(Mapear).OrderBy(p => p.Nome).ToList();
    }

    public async Task<List<ProdutoViewModel>> ObterAtivosAsync()
    {
        var produtos = await _produtoRepository.ObterAtivosAsync();
        return produtos.Select(Mapear).OrderBy(p => p.Nome).ToList();
    }

    public async Task<ProdutoViewModel?> ObterPorIdAsync(int id)
    {
        var produto = await _produtoRepository.ObterPorIdAsync(id);
        return produto is null ? null : Mapear(produto);
    }

    public async Task CriarAsync(ProdutoViewModel viewModel)
    {
        Validar(viewModel);

        var produto = new Produto();
        Aplicar(viewModel, produto);

        await _produtoRepository.AdicionarAsync(produto);
        await _produtoRepository.SalvarAlteracoesAsync();
    }

    public async Task AtualizarAsync(ProdutoViewModel viewModel)
    {
        Validar(viewModel);

        var produto = await _produtoRepository.ObterPorIdAsync(viewModel.Id)
            ?? throw new KeyNotFoundException("Produto nao encontrado.");

        Aplicar(viewModel, produto);
        produto.MarcarAtualizacao();

        _produtoRepository.Atualizar(produto);
        await _produtoRepository.SalvarAlteracoesAsync();
    }

    public async Task InativarAsync(int id)
    {
        var produto = await _produtoRepository.ObterPorIdAsync(id)
            ?? throw new KeyNotFoundException("Produto nao encontrado.");

        produto.Inativar();
        _produtoRepository.Atualizar(produto);
        await _produtoRepository.SalvarAlteracoesAsync();
    }

    private static void Validar(ProdutoViewModel viewModel)
    {
        if (string.IsNullOrWhiteSpace(viewModel.Nome))
        {
            throw new InvalidOperationException("Informe o nome do produto.");
        }

        if (viewModel.ValorSugerido < 0)
        {
            throw new InvalidOperationException("O valor sugerido nao pode ser negativo.");
        }
    }

    private static void Aplicar(ProdutoViewModel viewModel, Produto produto)
    {
        produto.Nome = viewModel.Nome.Trim();
        produto.ValorSugerido = viewModel.ValorSugerido;
        produto.Observacao = viewModel.Observacao?.Trim();
    }

    private static ProdutoViewModel Mapear(Produto produto)
    {
        return new ProdutoViewModel
        {
            Id = produto.Id,
            Nome = produto.Nome,
            ValorSugerido = produto.ValorSugerido,
            Observacao = produto.Observacao,
            Ativo = produto.Ativo
        };
    }
}
