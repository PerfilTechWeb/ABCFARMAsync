using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbcFarma.Domain.Entities;

[Table("TabelaABCFarmaWS")]
public class Produto
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ID_PRODUTO", TypeName = "decimal(9,0)")]
    public decimal IdProduto { get; set; }

    [Column("EAN")][MaxLength(13)]
    public string? Ean { get; set; }

    [Column("REGISTRO_ANVISA")][MaxLength(13)]
    public string? RegistroAnvisa { get; set; }

    [Column("GGREM")][MaxLength(15)]
    public string? Ggrem { get; set; }

    [Column("NOME")][MaxLength(50)]
    public string? Nome { get; set; }

    [Column("DESCRICAO")][MaxLength(45)]
    public string? Descricao { get; set; }

    [Column("COMPOSICAO")][MaxLength(254)]
    public string? Composicao { get; set; }

    [Column("QTD_EMBALAGEM", TypeName = "decimal(3,0)")]
    public decimal? QtdEmbalagem { get; set; }

    [Column("PF_20", TypeName = "decimal(12,2)")]  public decimal? Pf20 { get; set; }
    [Column("PMC_20", TypeName = "decimal(12,2)")] public decimal? Pmc20 { get; set; }
    [Column("PF_18", TypeName = "decimal(12,2)")]  public decimal? Pf18 { get; set; }
    [Column("PMC_18", TypeName = "decimal(12,2)")] public decimal? Pmc18 { get; set; }
    [Column("PF_17", TypeName = "decimal(12,2)")]  public decimal? Pf17 { get; set; }
    [Column("PMC_17", TypeName = "decimal(12,2)")] public decimal? Pmc17 { get; set; }
    [Column("PF_17_5", TypeName = "decimal(12,2)")] public decimal? Pf17_5 { get; set; }
    [Column("PMC_17_5", TypeName = "decimal(12,2)")] public decimal? Pmc17_5 { get; set; }
    [Column("PF_12", TypeName = "decimal(12,2)")]  public decimal? Pf12 { get; set; }
    [Column("PMC_12", TypeName = "decimal(12,2)")] public decimal? Pmc12 { get; set; }
    [Column("PF_0", TypeName = "decimal(12,2)")]   public decimal? Pf0 { get; set; }
    [Column("PMC_0", TypeName = "decimal(12,2)")]  public decimal? Pmc0 { get; set; }

    [Column("PERCENTUAL_IPI", TypeName = "decimal(6,2)")]
    public decimal? PercentualIpi { get; set; }

    [Column("DATA_VIGENCIA")]
    public DateOnly? DataVigencia { get; set; }

    [Column("NOVO")]
    public bool? Novo { get; set; }

    [Column("VARIACAO_PRECO")][MaxLength(1)]
    public string? VariacaoPreco { get; set; }

    [Column("PF_17_ALC", TypeName = "decimal(12,2)")]    public decimal? Pf17Alc { get; set; }
    [Column("PMC_17_ALC", TypeName = "decimal(12,2)")]   public decimal? Pmc17Alc { get; set; }
    [Column("PF_17_5_ALC", TypeName = "decimal(12,2)")]  public decimal? Pf17_5Alc { get; set; }
    [Column("PMC_17_5_ALC", TypeName = "decimal(12,2)")] public decimal? Pmc17_5Alc { get; set; }
    [Column("PF_18_ALC", TypeName = "decimal(12,2)")]    public decimal? Pf18Alc { get; set; }
    [Column("PMC_18_ALC", TypeName = "decimal(12,2)")]   public decimal? Pmc18Alc { get; set; }

    [Column("NCM")][MaxLength(10)]                public string? Ncm { get; set; }
    [Column("ID_TARJA")][MaxLength(2)]            public string? IdTarja { get; set; }
    [Column("CLASSE_TERAPEUTICA")][MaxLength(100)] public string? ClasseTerapeutica { get; set; }
    [Column("PORTARIA_344_98")][MaxLength(2)]     public string? Portaria344_98 { get; set; }
    [Column("PRODUTO_REFERENCIA")][MaxLength(50)] public string? ProdutoReferencia { get; set; }
    [Column("CAS")][MaxLength(90)]                public string? Cas { get; set; }
    [Column("DCB")][MaxLength(240)]               public string? Dcb { get; set; }
    [Column("ATC_CODE")][MaxLength(7)]            public string? AtcCode { get; set; }

    [Column("CAP")]       public bool? Cap { get; set; }
    [Column("CONFAZ_87")] public bool? Confaz87 { get; set; }

    [Column("TISS_TUSS")][MaxLength(8)] public string? TissTuss { get; set; }
    [Column("CEST")][MaxLength(9)]      public string? Cest { get; set; }

    [Column("ID_FABRICANTE", TypeName = "decimal(9,0)")]
    public decimal? IdFabricante { get; set; }

    [Column("NOME_FABRICANTE")][MaxLength(30)]        public string? NomeFabricante { get; set; }
    [Column("ID_LCCT")][MaxLength(1)]                 public string? IdLcct { get; set; }
    [Column("DESCRICAO_LISTA")][MaxLength(15)]         public string? DescricaoLista { get; set; }
    [Column("ID_REGIME_PRECO")][MaxLength(1)]          public string? IdRegimePreco { get; set; }
    [Column("DESCRICAO_REGIME_PRECO")][MaxLength(30)]  public string? DescricaoRegimePreco { get; set; }
    [Column("ID_TIPO_PRODUTO")][MaxLength(1)]          public string? IdTipoProduto { get; set; }
    [Column("DESCRICAO_TIPO_PRODUTO")][MaxLength(20)]  public string? DescricaoTipoProduto { get; set; }

    [Column("PF_19", TypeName = "decimal(12,2)")]        public decimal? Pf19 { get; set; }
    [Column("PMC_19", TypeName = "decimal(12,2)")]       public decimal? Pmc19 { get; set; }
    [Column("PF_19_5", TypeName = "decimal(12,2)")]      public decimal? Pf19_5 { get; set; }
    [Column("PMC_19_5", TypeName = "decimal(12,2)")]     public decimal? Pmc19_5 { get; set; }
    [Column("PF_19_ALC", TypeName = "decimal(12,2)")]    public decimal? Pf19Alc { get; set; }
    [Column("PMC_19_ALC", TypeName = "decimal(12,2)")]   public decimal? Pmc19Alc { get; set; }
    [Column("PF_19_5_ALC", TypeName = "decimal(12,2)")]  public decimal? Pf19_5Alc { get; set; }
    [Column("PMC_19_5_ALC", TypeName = "decimal(12,2)")] public decimal? Pmc19_5Alc { get; set; }
    [Column("PF_20_ALC", TypeName = "decimal(12,2)")]    public decimal? Pf20Alc { get; set; }
    [Column("PMC_20_ALC", TypeName = "decimal(12,2)")]   public decimal? Pmc20Alc { get; set; }
    [Column("PF_20_5", TypeName = "decimal(12,2)")]      public decimal? Pf20_5 { get; set; }
    [Column("PMC_20_5", TypeName = "decimal(12,2)")]     public decimal? Pmc20_5 { get; set; }
    [Column("PF_21", TypeName = "decimal(12,2)")]        public decimal? Pf21 { get; set; }
    [Column("PMC_21", TypeName = "decimal(12,2)")]       public decimal? Pmc21 { get; set; }
    [Column("PF_22", TypeName = "decimal(12,2)")]        public decimal? Pf22 { get; set; }
    [Column("PMC_22", TypeName = "decimal(12,2)")]       public decimal? Pmc22 { get; set; }
    [Column("PF_22_5", TypeName = "decimal(12,2)")]      public decimal? Pf22_5 { get; set; }
    [Column("PMC_22_5", TypeName = "decimal(12,2)")]     public decimal? Pmc22_5 { get; set; }
    [Column("PF_23", TypeName = "decimal(12,2)")]        public decimal? Pf23 { get; set; }
    [Column("PMC_23", TypeName = "decimal(12,2)")]       public decimal? Pmc23 { get; set; }

    [Column("ATUALIZADO_EM")]
    public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;
}
