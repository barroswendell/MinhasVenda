using Microsoft.AspNetCore.Mvc;
using MinhasVenda.Application.Interfaces;

namespace MinhasVenda.Web.Controllers;

public class DashboardController : Controller
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _dashboardService.ObterDashboardAsync());
    }
}
