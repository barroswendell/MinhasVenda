using MinhasVenda.Application.ViewModels;

namespace MinhasVenda.Application.Interfaces;

public interface IProdutoService
{
    Task<List<ProdutoViewModel>> ObterTodosAsync();
    Task<List<ProdutoViewModel>> ObterAtivosAsync();
    Task<ProdutoViewModel?> ObterPorIdAsync(int id);
    Task CriarAsync(ProdutoViewModel viewModel);
    Task AtualizarAsync(ProdutoViewModel viewModel);
    Task InativarAsync(int id);
}
