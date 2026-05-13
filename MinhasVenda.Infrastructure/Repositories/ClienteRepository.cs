using Microsoft.EntityFrameworkCore;
using MinhasVenda.Domain.Entities;
using MinhasVenda.Domain.Interfaces;
using MinhasVenda.Infrastructure.Data;

namespace MinhasVenda.Infrastructure.Repositories;

public class ClienteRepository : Repository<Cliente>, IClienteRepository
{
    public ClienteRepository(MinhasVendaDbContext context) : base(context)
    {
    }

    public Task<List<Cliente>> ObterAtivosAsync()
    {
        return DbSet.AsNoTracking()
            .Where(c => c.Ativo)
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }
}
