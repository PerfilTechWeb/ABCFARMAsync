using System;
using System.Globalization;
using AbcFarma.Application.DTOs;
using AbcFarma.Domain.Entities;

namespace AbcFarma.Application.Mappers;

public static class ProdutoMapper
{
    private static decimal? D(string? v) =>
        decimal.TryParse(v, NumberStyles.Any, CultureInfo.InvariantCulture, out var r) ? r : null;

    private static bool? B(string? v) =>
        v is null ? null : v.Trim() == "1";

    private static DateOnly? Dt(string? v) =>
        DateOnly.TryParse(v, out var r) ? r : null;

    private static string? S(string? v) =>
        string.IsNullOrWhiteSpace(v) || v.Trim().Equals("null", StringComparison.OrdinalIgnoreCase)
            ? null : v.Trim();

    public static Produto ToEntity(AbcFarmaItemJson s) => new()
    {
        IdProduto            = D(s.ID_PRODUTO) ?? 0,
        Ean                  = S(s.EAN),
        RegistroAnvisa       = S(s.REGISTRO_ANVISA),
        Ggrem                = S(s.GGREM),
        Nome                 = S(s.NOME),
        Descricao            = S(s.DESCRICAO),
        Composicao           = S(s.COMPOSICAO),
        QtdEmbalagem         = D(s.QTD_EMBALAGEM),
        Pf20                 = D(s.PF_20),    Pmc20    = D(s.PMC_20),
        Pf18                 = D(s.PF_18),    Pmc18    = D(s.PMC_18),
        Pf17                 = D(s.PF_17),    Pmc17    = D(s.PMC_17),
        Pf17_5               = D(s.PF_17_5),  Pmc17_5  = D(s.PMC_17_5),
        Pf12                 = D(s.PF_12),    Pmc12    = D(s.PMC_12),
        Pf0                  = D(s.PF_0),     Pmc0     = D(s.PMC_0),
        PercentualIpi        = D(s.PERCENTUAL_IPI),
        DataVigencia         = Dt(s.DATA_VIGENCIA),
        Novo                 = B(s.NOVO),
        VariacaoPreco        = S(s.VARIACAO_PRECO),
        Pf17Alc              = D(s.PF_17_ALC),    Pmc17Alc   = D(s.PMC_17_ALC),
        Pf17_5Alc            = D(s.PF_17_5_ALC),  Pmc17_5Alc = D(s.PMC_17_5_ALC),
        Pf18Alc              = D(s.PF_18_ALC),    Pmc18Alc   = D(s.PMC_18_ALC),
        Ncm                  = S(s.NCM),
        IdTarja              = S(s.ID_TARJA),
        ClasseTerapeutica    = S(s.CLASSE_TERAPEUTICA),
        Portaria344_98       = S(s.PORTARIA_344_98),
        ProdutoReferencia    = S(s.PRODUTO_REFERENCIA),
        Cas                  = S(s.CAS),
        Dcb                  = S(s.DCB),
        AtcCode              = S(s.ATC_CODE),
        Cap                  = B(s.CAP),
        Confaz87             = B(s.CONFAZ_87),
        TissTuss             = S(s.TISS_TUSS),
        Cest                 = S(s.CEST),
        IdFabricante         = D(s.ID_FABRICANTE),
        NomeFabricante       = S(s.NOME_FABRICANTE),
        IdLcct               = S(s.ID_LCCT),
        DescricaoLista       = S(s.DESCRICAO_LISTA),
        IdRegimePreco        = S(s.ID_REGIME_PRECO),
        DescricaoRegimePreco = S(s.DESCRICAO_REGIME_PRECO),
        IdTipoProduto        = S(s.ID_TIPO_PRODUTO),
        DescricaoTipoProduto = S(s.DESCRICAO_TIPO_PRODUTO),
        Pf19                 = D(s.PF_19),       Pmc19      = D(s.PMC_19),
        Pf19_5               = D(s.PF_19_5),     Pmc19_5    = D(s.PMC_19_5),
        Pf19Alc              = D(s.PF_19_ALC),   Pmc19Alc   = D(s.PMC_19_ALC),
        Pf19_5Alc            = D(s.PF_19_5_ALC), Pmc19_5Alc = D(s.PMC_19_5_ALC),
        Pf20Alc              = D(s.PF_20_ALC),   Pmc20Alc   = D(s.PMC_20_ALC),
        Pf20_5               = D(s.PF_20_5),     Pmc20_5    = D(s.PMC_20_5),
        Pf21                 = D(s.PF_21),       Pmc21      = D(s.PMC_21),
        Pf22                 = D(s.PF_22),       Pmc22      = D(s.PMC_22),
        Pf22_5               = D(s.PF_22_5),     Pmc22_5    = D(s.PMC_22_5),
        Pf23                 = D(s.PF_23),       Pmc23      = D(s.PMC_23),
        AtualizadoEm         = DateTime.UtcNow,
    };

    public static ProdutoDto ToDto(Produto e) => new(
        e.IdProduto, e.Ean, e.RegistroAnvisa, e.Ggrem, e.Nome, e.Descricao, e.Composicao,
        e.QtdEmbalagem,
        e.Pf20, e.Pmc20, e.Pf18, e.Pmc18, e.Pf17, e.Pmc17, e.Pf17_5, e.Pmc17_5,
        e.Pf12, e.Pmc12, e.Pf0, e.Pmc0,
        e.PercentualIpi, e.DataVigencia, e.Novo, e.VariacaoPreco,
        e.Pf17Alc, e.Pmc17Alc, e.Pf17_5Alc, e.Pmc17_5Alc, e.Pf18Alc, e.Pmc18Alc,
        e.Ncm, e.IdTarja, e.ClasseTerapeutica, e.Portaria344_98, e.ProdutoReferencia,
        e.Cas, e.Dcb, e.AtcCode, e.Cap, e.Confaz87, e.TissTuss, e.Cest,
        e.IdFabricante, e.NomeFabricante, e.IdLcct, e.DescricaoLista,
        e.IdRegimePreco, e.DescricaoRegimePreco, e.IdTipoProduto, e.DescricaoTipoProduto,
        e.Pf19, e.Pmc19, e.Pf19_5, e.Pmc19_5,
        e.Pf19Alc, e.Pmc19Alc, e.Pf19_5Alc, e.Pmc19_5Alc,
        e.Pf20Alc, e.Pmc20Alc, e.Pf20_5, e.Pmc20_5,
        e.Pf21, e.Pmc21, e.Pf22, e.Pmc22, e.Pf22_5, e.Pmc22_5,
        e.Pf23, e.Pmc23,
        e.AtualizadoEm
    );
}