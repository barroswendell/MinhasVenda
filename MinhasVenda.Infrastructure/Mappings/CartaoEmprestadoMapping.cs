using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MinhasVenda.Domain.Entities;

namespace MinhasVenda.Infrastructure.Mappings;

public class CartaoEmprestadoMapping : IEntityTypeConfiguration<CartaoEmprestado>
{
    public void Configure(EntityTypeBuilder<CartaoEmprestado> builder)
    {
        builder.ToTable("CartoesEmprestados");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.ValorUtilizado).HasPrecision(18, 2).IsRequired();
        builder.Property(c => c.ValorPago).HasPrecision(18, 2).IsRequired();
        builder.Property(c => c.ValorRestante).HasPrecision(18, 2).IsRequired();
        builder.Property(c => c.DataUtilizacao).IsRequired();
        builder.Property(c => c.DataVencimento).IsRequired();
        builder.Property(c => c.StatusCartaoEmprestado).IsRequired();
        builder.Property(c => c.Observacao).HasMaxLength(500);
        builder.Property(c => c.DataCadastro).IsRequired();
        builder.Property(c => c.Ativo).IsRequired();
    }
}
