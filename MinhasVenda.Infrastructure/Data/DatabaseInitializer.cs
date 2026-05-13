using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MinhasVenda.Infrastructure.Data;

public static class DatabaseInitializer
{
    public static async Task InicializarAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MinhasVendaDbContext>();

        await context.Database.MigrateAsync();
        await AdminSeed.GarantirUsuarioAdminAsync(serviceProvider);
    }
}
