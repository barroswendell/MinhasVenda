using Microsoft.Extensions.DependencyInjection;
using MinhasVenda.Domain.Entities;
using MinhasVenda.Domain.Security;

namespace MinhasVenda.Infrastructure.Data;

public static class AdminSeed
{
    public const string LoginAdmin = "admin";
    public const string SenhaAdmin = "Admin@123";

    public static async Task GarantirUsuarioAdminAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MinhasVendaDbContext>();

        if (context.Usuarios.Any(u => u.Login == LoginAdmin))
        {
            return;
        }

        var salt = SenhaHasher.CriarSalt();
        await context.Usuarios.AddAsync(new Usuario
        {
            Nome = "Administradora",
            Login = LoginAdmin,
            Salt = salt,
            SenhaHash = SenhaHasher.GerarHash(SenhaAdmin, salt),
            Administrador = true
        });

        await context.SaveChangesAsync();
    }
}
