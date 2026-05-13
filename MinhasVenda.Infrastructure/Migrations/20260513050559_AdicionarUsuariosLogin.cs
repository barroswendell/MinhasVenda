using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinhasVenda.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarUsuariosLogin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Login = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    SenhaHash = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Salt = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Administrador = table.Column<bool>(type: "bit", nullable: false),
                    UltimoAcesso = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Login",
                table: "Usuarios",
                column: "Login",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}
