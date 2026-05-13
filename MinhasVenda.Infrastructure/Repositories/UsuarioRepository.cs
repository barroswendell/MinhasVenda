using Microsoft.EntityFrameworkCore;
using MinhasVenda.Domain.Entities;
using MinhasVenda.Domain.Interfaces;
using MinhasVenda.Infrastructure.Data;

namespace MinhasVenda.Infrastructure.Repositories;

public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(MinhasVendaDbContext context) : base(context)
    {
    }

    public Task<Usuario?> ObterPorLoginAsync(string login)
    {
        return DbSet.FirstOrDefaultAsync(u => u.Ativo && u.Login == login);
    }
}
