using MinhasVenda.Application.Interfaces;
using MinhasVenda.Application.ViewModels;
using MinhasVenda.Domain.Interfaces;
using MinhasVenda.Domain.Security;

namespace MinhasVenda.Application.Services;

public class AutenticacaoService : IAutenticacaoService
{
    private readonly IUsuarioRepository _usuarioRepository;

    public AutenticacaoService(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<UsuarioAutenticadoViewModel?> AutenticarAsync(LoginViewModel viewModel)
    {
        if (string.IsNullOrWhiteSpace(viewModel.Login) || string.IsNullOrWhiteSpace(viewModel.Senha))
        {
            return null;
        }

        var usuario = await _usuarioRepository.ObterPorLoginAsync(viewModel.Login.Trim());
        if (usuario is null || !SenhaHasher.Verificar(viewModel.Senha, usuario.Salt, usuario.SenhaHash))
        {
            return null;
        }

        usuario.UltimoAcesso = DateTime.Now;
        usuario.MarcarAtualizacao();
        _usuarioRepository.Atualizar(usuario);
        await _usuarioRepository.SalvarAlteracoesAsync();

        return new UsuarioAutenticadoViewModel
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Login = usuario.Login,
            Administrador = usuario.Administrador
        };
    }
}
