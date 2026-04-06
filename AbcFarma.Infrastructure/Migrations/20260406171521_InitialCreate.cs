using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AbcFarma.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PRODUTOS",
                columns: table => new
                {
                    ID_PRODUTO = table.Column<decimal>(type: "numeric", nullable: false),
                    EAN = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: true),
                    REGISTRO_ANVISA = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: true),
                    GGREM = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    NOME = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    DESCRICAO = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true),
                    COMPOSICAO = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                    QTD_EMBALAGEM = table.Column<decimal>(type: "numeric(3,0)", nullable: true),
                    PF_20 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PMC_20 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PF_18 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PMC_18 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PF_17 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PMC_17 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PF_17_5 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PMC_17_5 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PF_12 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PMC_12 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PF_0 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PMC_0 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PERCENTUAL_IPI = table.Column<decimal>(type: "numeric(6,2)", nullable: true),
                    DATA_VIGENCIA = table.Column<DateOnly>(type: "date", nullable: true),
                    NOVO = table.Column<bool>(type: "boolean", nullable: true),
                    VARIACAO_PRECO = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    PF_17_ALC = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PMC_17_ALC = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PF_17_5_ALC = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PMC_17_5_ALC = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PF_18_ALC = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PMC_18_ALC = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    NCM = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    ID_TARJA = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    CLASSE_TERAPEUTICA = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PORTARIA_344_98 = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    PRODUTO_REFERENCIA = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CAS = table.Column<string>(type: "character varying(90)", maxLength: 90, nullable: true),
                    DCB = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: true),
                    ATC_CODE = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    CAP = table.Column<bool>(type: "boolean", nullable: true),
                    CONFAZ_87 = table.Column<bool>(type: "boolean", nullable: true),
                    TISS_TUSS = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    CEST = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    ID_FABRICANTE = table.Column<decimal>(type: "numeric(9,0)", nullable: true),
                    NOME_FABRICANTE = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    ID_LCCT = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    DESCRICAO_LISTA = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    ID_REGIME_PRECO = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    DESCRICAO_REGIME_PRECO = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    ID_TIPO_PRODUTO = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    DESCRICAO_TIPO_PRODUTO = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    PF_19 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PMC_19 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PF_19_5 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PMC_19_5 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PF_19_ALC = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PMC_19_ALC = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PF_19_5_ALC = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PMC_19_5_ALC = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PF_20_ALC = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PMC_20_ALC = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PF_20_5 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PMC_20_5 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PF_21 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PMC_21 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PF_22 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PMC_22 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PF_22_5 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PMC_22_5 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PF_23 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    PMC_23 = table.Column<decimal>(type: "numeric(12,2)", nullable: true),
                    ATUALIZADO_EM = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PRODUTOS", x => x.ID_PRODUTO);
                });

            migrationBuilder.CreateTable(
                name: "sync_logs",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    iniciado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    finalizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    total_produtos = table.Column<int>(type: "integer", nullable: true),
                    paginas_consumidas = table.Column<int>(type: "integer", nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    mensagem_erro = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    iniciado_por = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sync_logs", x => x.id);
                });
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
