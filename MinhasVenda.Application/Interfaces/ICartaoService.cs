using MinhasVenda.Application.ViewModels;

namespace MinhasVenda.Application.Interfaces;

public interface ICartaoService
{
    Task<List<CartaoViewModel>> ObterTodosAsync();
    Task<List<CartaoViewModel>> ObterAtivosAsync();
    Task<CartaoViewModel?> ObterPorIdAsync(int id);
    Task CriarAsync(CartaoViewModel viewModel);
    Task AtualizarAsync(CartaoViewModel viewModel);
    Task InativarAsync(int id);
}
