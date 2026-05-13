using MinhasVenda.Application.ViewModels;

namespace MinhasVenda.Application.Interfaces;

public interface IAutenticacaoService
{
    Task<UsuarioAutenticadoViewModel?> AutenticarAsync(LoginViewModel viewModel);
}
