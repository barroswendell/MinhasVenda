using Microsoft.EntityFrameworkCore;
using MinhasVenda.Domain.Entities;
using MinhasVenda.Domain.Enums;
using MinhasVenda.Domain.Interfaces;
using MinhasVenda.Infrastructure.Data;

namespace MinhasVenda.Infrastructure.Repositories;

public class VendaRepository : Repository<Venda>, IVendaRepository
{
    public VendaRepository(MinhasVendaDbContext context) : base(context)
    {
    }

    public Task<List<Venda>> ObterComClienteAsync(int? clienteId, StatusVenda? status, DateTime? inicio, DateTime? fim)
    {
        var query = DbSet.AsNoTracking()
            .Include(v => v.Cliente)
            .Include(v => v.Produto)
            .Where(v => v.Ativo);

        if (clienteId.HasValue)
        {
            query = query.Where(v => v.ClienteId == clienteId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(v => v.StatusVenda == status.Value);
        }

        if (inicio.HasValue)
        {
            query = query.Where(v => v.DataVenda.Date >= inicio.Value.Date);
        }

        if (fim.HasValue)
        {
            query = query.Where(v => v.DataVenda.Date <= fim.Value.Date);
        }

        return query.OrderByDescending(v => v.DataVenda).ThenBy(v => v.Cliente!.Nome).ToListAsync();
    }

    public Task<Venda?> ObterPorIdComClienteAsync(int id)
    {
        return DbSet.AsNoTracking()
            .Include(v => v.Cliente)
            .Include(v => v.Produto)
            .FirstOrDefaultAsync(v => v.Id == id && v.Ativo);
    }

    public Task<List<Venda>> ObterVencidasAsync()
    {
        var hoje = DateTime.Today;
        return DbSet.AsNoTracking()
            .Include(v => v.Cliente)
            .Include(v => v.Produto)
            .Where(v => v.Ativo && v.DataVencimento.Date < hoje && v.ValorRestante > 0)
            .OrderBy(v => v.DataVencimento)
            .ToListAsync();
    }
}
