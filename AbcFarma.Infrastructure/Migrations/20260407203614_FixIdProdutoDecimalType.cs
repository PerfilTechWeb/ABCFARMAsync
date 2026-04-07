using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AbcFarma.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixIdProdutoDecimalType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "ID_PRODUTO",
                table: "TabelaABCFarmaWS",
                type: "decimal(9,0)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "ID_PRODUTO",
                table: "TabelaABCFarmaWS",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(9,0)");
        }
    }
}
