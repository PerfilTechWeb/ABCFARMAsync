using System;
using System.Threading.Tasks;
using AbcFarma.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AbcFarma.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Produtos.AnyAsync()) return;

        db.Produtos.AddRange(
            new Produto
            {
                IdProduto            = 2,
                Ean                  = "7891106000888",
                RegistroAnvisa       = "1705601050021",
                Ggrem                = "538916030026517",
                Nome                 = "ASPIRINA C EFERVESC",
                Descricao            = "400+240mg cx 50 env x 2 com efv sb limao",
                Composicao           = "ACIDO ACETILSALICILICO+ACIDO ASCORBICO",
                QtdEmbalagem         = 0,
                Pf20 = 381.65m,  Pmc20 = 511.97m,
                Pf18 = 372.34m,  Pmc18 = 499.48m,
                Pf17 = 367.86m,  Pmc17 = 493.47m,
                Pf17_5 = 0m,     Pmc17_5 = 0m,
                Pf12 = 0m,       Pmc12 = 0m,
                Pf0  = 0m,       Pmc0  = 0m,
                PercentualIpi        = 0m,
                DataVigencia         = new DateOnly(2025, 4, 17),
                Novo                 = false,
                VariacaoPreco        = null,
                Pf17Alc = 0m,    Pmc17Alc   = 0m,
                Pf17_5Alc = 0m,  Pmc17_5Alc = 0m,
                Pf18Alc = 332.45m, Pmc18Alc = 459.59m,
                Ncm                  = "30045090",
                IdTarja              = "VL",
                ClasseTerapeutica    = "ANALGESICOS NAO NARCOTICOS E ANTIPIRETICOS ISENTOS DE PRESCRICAO",
                Portaria344_98       = null,
                ProdutoReferencia    = null,
                Cas                  = "50817;50782",
                Dcb                  = "104",
                AtcCode              = "N02B2",
                Cap                  = false,
                Confaz87             = false,
                TissTuss             = "90344537",
                Cest                 = "1300401",
                IdFabricante         = 21,
                NomeFabricante       = "BAYER",
                IdLcct               = "-",
                DescricaoLista       = "LISTA NEGATIVA",
                IdRegimePreco        = "X",
                DescricaoRegimePreco = "LIBERADO FABRICANTE",
                IdTipoProduto        = "O",
                DescricaoTipoProduto = "OUTROS",
                Pf19 = 376.94m,  Pmc19    = 505.65m,
                Pf19Alc = 336.55m, Pmc19Alc = 465.26m,
                Pf20Alc = 340.76m, Pmc20Alc = 471.08m,
                Pf21 = 0m,       Pmc21    = 0m,
                Pf22 = 391.44m,  Pmc22    = 525.10m,
                AtualizadoEm         = DateTime.UtcNow
            },
            new Produto
            {
                IdProduto            = 12300,
                Ean                  = "7891158000942",
                RegistroAnvisa       = "1055303150036",
                Ggrem                = "500202401113318",
                Nome                 = "DEPAKENE",
                Descricao            = "250mg fr 25 cap",
                Composicao           = "VALPROATO DE SODIO",
                QtdEmbalagem         = 0,
                Pf20 = 26.55m,   Pmc20 = 36.71m,
                Pf18 = 25.91m,   Pmc18 = 35.81m,
                Pf17 = 25.60m,   Pmc17 = 35.38m,
                Pf17_5 = 0m,     Pmc17_5 = 0m,
                Pf12 = 0m,       Pmc12 = 0m,
                Pf0  = 0m,       Pmc0  = 0m,
                PercentualIpi        = 0m,
                DataVigencia         = new DateOnly(2025, 4, 1),
                Novo                 = false,
                VariacaoPreco        = null,
                Pf17Alc = 0m,    Pmc17Alc   = 0m,
                Pf17_5Alc = 0m,  Pmc17_5Alc = 0m,
                Pf18Alc = 25.91m, Pmc18Alc  = 35.81m,
                Ncm                  = "30049099",
                IdTarja              = "TV",
                ClasseTerapeutica    = "ANTIEPILEPTICOS",
                Portaria344_98       = "C1",
                ProdutoReferencia    = null,
                Cas                  = "99661",
                Dcb                  = "372",
                AtcCode              = "N03AG01",
                Cap                  = false,
                Confaz87             = false,
                TissTuss             = "90000323",
                Cest                 = "1300100",
                IdFabricante         = 3,
                NomeFabricante       = "ABBOTT",
                IdLcct               = "+",
                DescricaoLista       = "LISTA POSITIVA",
                IdRegimePreco        = "M",
                DescricaoRegimePreco = "MONITORADO",
                IdTipoProduto        = "R",
                DescricaoTipoProduto = "REFERENCIA",
                Pf19 = 26.23m,   Pmc19    = 36.25m,
                Pf19Alc = 26.23m, Pmc19Alc = 36.25m,
                Pf20Alc = 26.55m, Pmc20Alc = 36.71m,
                Pf21 = 0m,       Pmc21    = 0m,
                Pf22 = 27.24m,   Pmc22    = 37.65m,
                AtualizadoEm         = DateTime.UtcNow
            }
        );

        await db.SaveChangesAsync();
        Console.WriteLine("[Seed] 2 produtos inseridos com sucesso.");
    }
}