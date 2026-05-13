using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinhasVenda.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarUsuarioAdminPadrao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF NOT EXISTS (SELECT 1 FROM [Usuarios] WHERE [Login] = N'admin')
                BEGIN
                    INSERT INTO [Usuarios]
                        ([Nome], [Login], [SenhaHash], [Salt], [Administrador], [UltimoAcesso], [DataCadastro], [DataAtualizacao], [Ativo])
                    VALUES
                        (N'Administradora', N'admin', N'9aXC7fwiPad9uggjKovWSgQP29yVtunuSMThAqwhGwE=', N'MinhasVendaAdminSalt2026', 1, NULL, SYSDATETIME(), NULL, 1)
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DELETE FROM [Usuarios]
                WHERE [Login] = N'admin'
                  AND [SenhaHash] = N'9aXC7fwiPad9uggjKovWSgQP29yVtunuSMThAqwhGwE='
                  AND [Salt] = N'MinhasVendaAdminSalt2026'
                """);
        }
    }
}
