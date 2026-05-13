using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MinhasVenda.Domain.Entities;

namespace MinhasVenda.Infrastructure.Mappings;

public class EmprestimoMapping : IEntityTypeConfiguration<Emprestimo>
{
    public void Configure(EntityTypeBuilder<Emprestimo> builder)
    {
        builder.ToTable("Emprestimos");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.ValorEmprestado).HasPrecision(18, 2).IsRequired();
        builder.Property(e => e.PorcentagemJuros).HasPrecision(9, 2).IsRequired();
        builder.Property(e => e.ValorJuros).HasPrecision(18, 2).IsRequired();
        builder.Property(e => e.ValorTotalComJuros).HasPrecision(18, 2).IsRequired();
        builder.Property(e => e.ValorPago).HasPrecision(18, 2).IsRequired();
        builder.Property(e => e.ValorRestante).HasPrecision(18, 2).IsRequired();
        builder.Property(e => e.DataEmprestimo).IsRequired();
        builder.Property(e => e.DataVencimento).IsRequired();
        builder.Property(e => e.StatusEmprestimo).IsRequired();
        builder.Property(e => e.Observacao).HasMaxLength(500);
        builder.Property(e => e.DataCadastro).IsRequired();
        builder.Property(e => e.Ativo).IsRequired();
    }
}
