using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AbcFarma.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PRODUTOS",
                columns: table => new
                {
                    ID_PRODUTO = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    EAN = table.Column<string>(type: "varchar(13)", maxLength: 13, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    REGISTRO_ANVISA = table.Column<string>(type: "varchar(13)", maxLength: 13, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    GGREM = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NOME = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DESCRICAO = table.Column<string>(type: "varchar(45)", maxLength: 45, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    COMPOSICAO = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    QTD_EMBALAGEM = table.Column<decimal>(type: "decimal(3,0)", nullable: true),
                    PF_20 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PMC_20 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PF_18 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PMC_18 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PF_17 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PMC_17 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PF_17_5 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PMC_17_5 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PF_12 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PMC_12 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PF_0 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PMC_0 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PERCENTUAL_IPI = table.Column<decimal>(type: "decimal(6,2)", nullable: true),
                    DATA_VIGENCIA = table.Column<DateOnly>(type: "date", nullable: true),
                    NOVO = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    VARIACAO_PRECO = table.Column<string>(type: "varchar(1)", maxLength: 1, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PF_17_ALC = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PMC_17_ALC = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PF_17_5_ALC = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PMC_17_5_ALC = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PF_18_ALC = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PMC_18_ALC = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    NCM = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ID_TARJA = table.Column<string>(type: "varchar(2)", maxLength: 2, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CLASSE_TERAPEUTICA = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PORTARIA_344_98 = table.Column<string>(type: "varchar(2)", maxLength: 2, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PRODUTO_REFERENCIA = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CAS = table.Column<string>(type: "varchar(90)", maxLength: 90, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DCB = table.Column<string>(type: "varchar(240)", maxLength: 240, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ATC_CODE = table.Column<string>(type: "varchar(7)", maxLength: 7, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CAP = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    CONFAZ_87 = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    TISS_TUSS = table.Column<string>(type: "varchar(8)", maxLength: 8, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CEST = table.Column<string>(type: "varchar(9)", maxLength: 9, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ID_FABRICANTE = table.Column<decimal>(type: "decimal(9,0)", nullable: true),
                    NOME_FABRICANTE = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ID_LCCT = table.Column<string>(type: "varchar(1)", maxLength: 1, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DESCRICAO_LISTA = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ID_REGIME_PRECO = table.Column<string>(type: "varchar(1)", maxLength: 1, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DESCRICAO_REGIME_PRECO = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ID_TIPO_PRODUTO = table.Column<string>(type: "varchar(1)", maxLength: 1, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DESCRICAO_TIPO_PRODUTO = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PF_19 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PMC_19 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PF_19_5 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PMC_19_5 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PF_19_ALC = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PMC_19_ALC = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PF_19_5_ALC = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PMC_19_5_ALC = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PF_20_ALC = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PMC_20_ALC = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PF_20_5 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PMC_20_5 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PF_21 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PMC_21 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PF_22 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PMC_22 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PF_22_5 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PMC_22_5 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PF_23 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    PMC_23 = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    ATUALIZADO_EM = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PRODUTOS", x => x.ID_PRODUTO);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "sync_logs",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    iniciado_em = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    finalizado_em = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    total_produtos = table.Column<int>(type: "int", nullable: true),
                    paginas_consumidas = table.Column<int>(type: "int", nullable: true),
                    status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    mensagem_erro = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    iniciado_por = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sync_logs", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PRODUTOS");

            migrationBuilder.DropTable(
                name: "sync_logs");
        }
    }
}
