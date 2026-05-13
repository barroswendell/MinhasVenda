using MinhasVenda.Application.ViewModels;

namespace MinhasVenda.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardViewModel> ObterDashboardAsync();
}
