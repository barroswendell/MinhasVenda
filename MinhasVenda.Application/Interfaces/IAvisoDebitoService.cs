using MinhasVenda.Application.ViewModels;

namespace MinhasVenda.Application.Interfaces;

public interface IAvisoDebitoService
{
    Task<List<AvisoDebitoViewModel>> ObterAvisosAsync();
}
