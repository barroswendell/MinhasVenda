using Microsoft.Extensions.DependencyInjection;
using MinhasVenda.Application.Interfaces;
using MinhasVenda.Application.Services;

namespace MinhasVenda.Application.DependencyInjection;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<IAutenticacaoService, AutenticacaoService>();
        services.AddScoped<IProdutoService, ProdutoService>();
        services.AddScoped<IVendaService, VendaService>();
        services.AddScoped<IEmprestimoService, EmprestimoService>();
        services.AddScoped<ICartaoService, CartaoService>();
        services.AddScoped<ICartaoEmprestadoService, CartaoEmprestadoService>();
        services.AddScoped<IAvisoDebitoService, AvisoDebitoService>();
        services.AddScoped<IDashboardService, DashboardService>();

        return services;
    }
}
