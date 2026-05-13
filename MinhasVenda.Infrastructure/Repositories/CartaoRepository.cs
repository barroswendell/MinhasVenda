using Microsoft.EntityFrameworkCore;
using MinhasVenda.Domain.Entities;
using MinhasVenda.Domain.Interfaces;
using MinhasVenda.Infrastructure.Data;

namespace MinhasVenda.Infrastructure.Repositories;

public class CartaoRepository : Repository<Cartao>, ICartaoRepository
{
    public CartaoRepository(MinhasVendaDbContext context) : base(context)
    {
    }

    public Task<List<Cartao>> ObterAtivosAsync()
    {
        return DbSet.AsNoTracking()
            .Where(c => c.Ativo)
            .OrderBy(c => c.NomeCartao)
            .ToListAsync();
    }
}
