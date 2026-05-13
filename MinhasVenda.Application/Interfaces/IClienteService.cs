using MinhasVenda.Application.ViewModels;

namespace MinhasVenda.Application.Interfaces;

public interface IClienteService
{
    Task<List<ClienteViewModel>> ObterTodosAsync();
    Task<List<ClienteViewModel>> ObterAtivosAsync();
    Task<ClienteViewModel?> ObterPorIdAsync(int id);
    Task CriarAsync(ClienteViewModel viewModel);
    Task AtualizarAsync(ClienteViewModel viewModel);
    Task InativarAsync(int id);
}
