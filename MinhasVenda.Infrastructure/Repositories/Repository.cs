using Microsoft.EntityFrameworkCore;
using MinhasVenda.Domain.Base;
using MinhasVenda.Domain.Interfaces;
using MinhasVenda.Infrastructure.Data;

namespace MinhasVenda.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : EntidadeBase
{
    protected readonly MinhasVendaDbContext Context;
    protected readonly DbSet<T> DbSet;

    public Repository(MinhasVendaDbContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    public virtual Task<T?> ObterPorIdAsync(int id)
    {
        return DbSet.FirstOrDefaultAsync(e => e.Id == id);
    }

    public virtual Task<List<T>> ObterTodosAsync()
    {
        return DbSet.AsNoTracking().Where(e => e.Ativo).ToListAsync();
    }

    public Task AdicionarAsync(T entidade)
    {
        return DbSet.AddAsync(entidade).AsTask();
    }

    public void Atualizar(T entidade)
    {
        DbSet.Update(entidade);
    }

    public Task<int> SalvarAlteracoesAsync()
    {
        return Context.SaveChangesAsync();
    }
}
