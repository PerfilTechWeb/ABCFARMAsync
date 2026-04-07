using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AbcFarma.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameProdutosTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_PRODUTOS",
                table: "PRODUTOS");

            migrationBuilder.RenameTable(
                name: "PRODUTOS",
                newName: "TabelaABCFarmaWS");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TabelaABCFarmaWS",
                table: "TabelaABCFarmaWS",
                column: "ID_PRODUTO");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_TabelaABCFarmaWS",
                table: "TabelaABCFarmaWS");

            migrationBuilder.RenameTable(
                name: "TabelaABCFarmaWS",
                newName: "PRODUTOS");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PRODUTOS",
                table: "PRODUTOS",
                column: "ID_PRODUTO");
        }
    }
}
