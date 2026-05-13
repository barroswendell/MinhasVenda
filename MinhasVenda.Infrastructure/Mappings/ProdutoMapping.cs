using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MinhasVenda.Domain.Entities;

namespace MinhasVenda.Infrastructure.Mappings;

public class ProdutoMapping : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.ToTable("Produtos");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nome).IsRequired().HasMaxLength(120);
        builder.Property(p => p.ValorSugerido).HasPrecision(18, 2).IsRequired();
        builder.Property(p => p.Observacao).HasMaxLength(500);
        builder.Property(p => p.DataCadastro).IsRequired();
        builder.Property(p => p.Ativo).IsRequired();

        builder.HasMany(p => p.Vendas)
            .WithOne(v => v.Produto)
            .HasForeignKey(v => v.ProdutoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
