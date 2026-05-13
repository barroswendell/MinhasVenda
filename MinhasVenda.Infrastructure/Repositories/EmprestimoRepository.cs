using Microsoft.EntityFrameworkCore;
using MinhasVenda.Domain.Entities;
using MinhasVenda.Domain.Enums;
using MinhasVenda.Domain.Interfaces;
using MinhasVenda.Infrastructure.Data;

namespace MinhasVenda.Infrastructure.Repositories;

public class EmprestimoRepository : Repository<Emprestimo>, IEmprestimoRepository
{
    public EmprestimoRepository(MinhasVendaDbContext context) : base(context)
    {
    }

    public Task<List<Emprestimo>> ObterComClienteAsync(int? clienteId, StatusEmprestimo? status, DateTime? inicio, DateTime? fim)
    {
        var query = DbSet.AsNoTracking()
            .Include(e => e.Cliente)
            .Where(e => e.Ativo);

        if (clienteId.HasValue)
        {
            query = query.Where(e => e.ClienteId == clienteId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(e => e.StatusEmprestimo == status.Value);
        }

        if (inicio.HasValue)
        {
            query = query.Where(e => e.DataEmprestimo.Date >= inicio.Value.Date);
        }

        if (fim.HasValue)
        {
            query = query.Where(e => e.DataEmprestimo.Date <= fim.Value.Date);
        }

        return query.OrderByDescending(e => e.DataEmprestimo).ThenBy(e => e.Cliente!.Nome).ToListAsync();
    }

    public Task<Emprestimo?> ObterPorIdComClienteAsync(int id)
    {
        return DbSet.AsNoTracking()
            .Include(e => e.Cliente)
            .FirstOrDefaultAsync(e => e.Id == id && e.Ativo);
    }

    public Task<List<Emprestimo>> ObterVencidosAsync()
    {
        var hoje = DateTime.Today;
        return DbSet.AsNoTracking()
            .Include(e => e.Cliente)
            .Where(e => e.Ativo && e.DataVencimento.Date < hoje && e.ValorRestante > 0)
            .OrderBy(e => e.DataVencimento)
            .ToListAsync();
    }
}
