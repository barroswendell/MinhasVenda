using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MinhasVenda.Domain.Entities;

namespace MinhasVenda.Infrastructure.Mappings;

public class VendaMapping : IEntityTypeConfiguration<Venda>
{
    public void Configure(EntityTypeBuilder<Venda> builder)
    {
        builder.ToTable("Vendas");
        builder.HasKey(v => v.Id);

        builder.Property(v => v.ValorTotal).HasPrecision(18, 2).IsRequired();
        builder.Property(v => v.ValorPago).HasPrecision(18, 2).IsRequired();
        builder.Property(v => v.ValorRestante).HasPrecision(18, 2).IsRequired();
        builder.Property(v => v.FormaPagamento).IsRequired();
        builder.Property(v => v.DataVenda).IsRequired();
        builder.Property(v => v.DataVencimento).IsRequired();
        builder.Property(v => v.StatusVenda).IsRequired();
        builder.Property(v => v.Observacao).HasMaxLength(500);
        builder.Property(v => v.DataCadastro).IsRequired();
        builder.Property(v => v.Ativo).IsRequired();
    }
}
