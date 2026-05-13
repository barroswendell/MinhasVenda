using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MinhasVenda.Domain.Entities;

namespace MinhasVenda.Infrastructure.Mappings;

public class UsuarioMapping : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Nome).IsRequired().HasMaxLength(120);
        builder.Property(u => u.Login).IsRequired().HasMaxLength(80);
        builder.Property(u => u.SenhaHash).IsRequired().HasMaxLength(120);
        builder.Property(u => u.Salt).IsRequired().HasMaxLength(120);
        builder.Property(u => u.Administrador).IsRequired();
        builder.Property(u => u.DataCadastro).IsRequired();
        builder.Property(u => u.Ativo).IsRequired();

        builder.HasIndex(u => u.Login).IsUnique();
    }
}
