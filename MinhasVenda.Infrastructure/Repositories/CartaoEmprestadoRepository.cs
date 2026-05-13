using Microsoft.EntityFrameworkCore;
using MinhasVenda.Domain.Entities;
using MinhasVenda.Domain.Enums;
using MinhasVenda.Domain.Interfaces;
using MinhasVenda.Infrastructure.Data;

namespace MinhasVenda.Infrastructure.Repositories;

public class CartaoEmprestadoRepository : Repository<CartaoEmprestado>, ICartaoEmprestadoRepository
{
    public CartaoEmprestadoRepository(MinhasVendaDbContext context) : base(context)
    {
    }

    public Task<List<CartaoEmprestado>> ObterComRelacionamentosAsync(int? clienteId, int? cartaoId, StatusCartaoEmprestado? status)
    {
        var query = DbSet.AsNoTracking()
            .Include(c => c.Cliente)
            .Include(c => c.Cartao)
            .Where(c => c.Ativo);

        if (clienteId.HasValue)
        {
            query = query.Where(c => c.ClienteId == clienteId.Value);
        }

        if (cartaoId.HasValue)
        {
            query = query.Where(c => c.CartaoId == cartaoId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(c => c.StatusCartaoEmprestado == status.Value);
        }

        return query.OrderByDescending(c => c.DataUtilizacao).ThenBy(c => c.Cliente!.Nome).ToListAsync();
    }

    public Task<CartaoEmprestado?> ObterPorIdComRelacionamentosAsync(int id)
    {
        return DbSet.AsNoTracking()
            .Include(c => c.Cliente)
            .Include(c => c.Cartao)
            .FirstOrDefaultAsync(c => c.Id == id && c.Ativo);
    }

    public Task<List<CartaoEmprestado>> ObterVencidosAsync()
    {
        var hoje = DateTime.Today;
        return DbSet.AsNoTracking()
            .Include(c => c.Cliente)
            .Include(c => c.Cartao)
            .Where(c => c.Ativo && c.DataVencimento.Date < hoje && c.ValorRestante > 0)
            .OrderBy(c => c.DataVencimento)
            .ToListAsync();
    }
}
