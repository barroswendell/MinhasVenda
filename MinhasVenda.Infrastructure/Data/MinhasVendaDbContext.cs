using Microsoft.EntityFrameworkCore;
using MinhasVenda.Domain.Base;
using MinhasVenda.Domain.Entities;

namespace MinhasVenda.Infrastructure.Data;

public class MinhasVendaDbContext : DbContext
{
    public MinhasVendaDbContext(DbContextOptions<MinhasVendaDbContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Venda> Vendas => Set<Venda>();
    public DbSet<Emprestimo> Emprestimos => Set<Emprestimo>();
    public DbSet<Cartao> Cartoes => Set<Cartao>();
    public DbSet<CartaoEmprestado> CartoesEmprestados => Set<CartaoEmprestado>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MinhasVendaDbContext).Assembly);

        foreach (var property in modelBuilder.Model
                     .GetEntityTypes()
                     .SelectMany(entity => entity.GetProperties())
                     .Where(property => property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?)))
        {
            property.SetColumnType("timestamp without time zone");
        }

        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        AtualizarDatas();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void AtualizarDatas()
    {
        foreach (var entry in ChangeTracker.Entries<EntidadeBase>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.DataCadastro = DateTime.Now;
                entry.Entity.Ativo = true;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.DataAtualizacao = DateTime.Now;
            }
        }
    }
}
