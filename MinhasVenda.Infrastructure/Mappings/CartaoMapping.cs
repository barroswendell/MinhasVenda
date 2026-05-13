using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MinhasVenda.Domain.Entities;

namespace MinhasVenda.Infrastructure.Mappings;

public class CartaoMapping : IEntityTypeConfiguration<Cartao>
{
    public void Configure(EntityTypeBuilder<Cartao> builder)
    {
        builder.ToTable("Cartoes");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.NomeCartao).IsRequired().HasMaxLength(120);
        builder.Property(c => c.Bandeira).HasMaxLength(60);
        builder.Property(c => c.Limite).HasPrecision(18, 2).IsRequired();
        builder.Property(c => c.DiaFechamento).IsRequired();
        builder.Property(c => c.DiaVencimento).IsRequired();
        builder.Property(c => c.Observacao).HasMaxLength(500);
        builder.Property(c => c.DataCadastro).IsRequired();
        builder.Property(c => c.Ativo).IsRequired();

        builder.HasMany(c => c.CartoesEmprestados)
            .WithOne(c => c.Cartao)
            .HasForeignKey(c => c.CartaoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
