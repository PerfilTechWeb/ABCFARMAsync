using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AbcFarma.Application.DTOs;

/// <summary>
/// Converter que aceita tanto um array JSON quanto qualquer valor não-array (null, string "null", etc.)
/// retornando uma lista vazia nesses casos.
/// </summary>
public class FlexibleListConverter<T> : JsonConverter<List<T>>
{
    public override List<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.StartArray)
            return JsonSerializer.Deserialize<List<T>>(ref reader, options) ?? new();

        // Qualquer outro tipo (string, null, object) — consome o token e retorna vazio
        reader.Skip();
        return new();
    }

    public override void Write(Utf8JsonWriter writer, List<T> value, JsonSerializerOptions options)
        => JsonSerializer.Serialize(writer, value, options);
}

public class AbcFarmaResponse
{
    [JsonPropertyName("pagina")]
    public int? Pagina { get; set; }

    [JsonPropertyName("limit")]
    public string? Limit { get; set; }

    [JsonPropertyName("total_paginas")]
    public int TotalPaginas { get; set; }

    [JsonPropertyName("total_itens")]
    public string? TotalItens { get; set; }

    [JsonPropertyName("total_data")]
    public int TotalData { get; set; }

    [JsonPropertyName("data")]
    [JsonConverter(typeof(FlexibleListConverter<AbcFarmaItemJson>))]
    public List<AbcFarmaItemJson> Data { get; set; } = new();
}

public class AbcFarmaItemJson
{
    [JsonPropertyName("ID_PRODUTO")]             public string? ID_PRODUTO { get; set; }
    [JsonPropertyName("EAN")]                    public string? EAN { get; set; }
    [JsonPropertyName("REGISTRO_ANVISA")]        public string? REGISTRO_ANVISA { get; set; }
    [JsonPropertyName("GGREM")]                  public string? GGREM { get; set; }
    [JsonPropertyName("NOME")]                   public string? NOME { get; set; }
    [JsonPropertyName("DESCRICAO")]              public string? DESCRICAO { get; set; }
    [JsonPropertyName("COMPOSICAO")]             public string? COMPOSICAO { get; set; }
    [JsonPropertyName("QTD_EMBALAGEM")]          public string? QTD_EMBALAGEM { get; set; }
    [JsonPropertyName("PF_20")]                  public string? PF_20 { get; set; }
    [JsonPropertyName("PMC_20")]                 public string? PMC_20 { get; set; }
    [JsonPropertyName("PF_18")]                  public string? PF_18 { get; set; }
    [JsonPropertyName("PMC_18")]                 public string? PMC_18 { get; set; }
    [JsonPropertyName("PF_17")]                  public string? PF_17 { get; set; }
    [JsonPropertyName("PMC_17")]                 public string? PMC_17 { get; set; }
    [JsonPropertyName("PF_17_5")]                public string? PF_17_5 { get; set; }
    [JsonPropertyName("PMC_17_5")]               public string? PMC_17_5 { get; set; }
    [JsonPropertyName("PF_12")]                  public string? PF_12 { get; set; }
    [JsonPropertyName("PMC_12")]                 public string? PMC_12 { get; set; }
    [JsonPropertyName("PF_0")]                   public string? PF_0 { get; set; }
    [JsonPropertyName("PMC_0")]                  public string? PMC_0 { get; set; }
    [JsonPropertyName("PERCENTUAL_IPI")]         public string? PERCENTUAL_IPI { get; set; }
    [JsonPropertyName("DATA_VIGENCIA")]          public string? DATA_VIGENCIA { get; set; }
    [JsonPropertyName("NOVO")]                   public string? NOVO { get; set; }
    [JsonPropertyName("VARIACAO_PRECO")]         public string? VARIACAO_PRECO { get; set; }
    [JsonPropertyName("PF_17_ALC")]              public string? PF_17_ALC { get; set; }
    [JsonPropertyName("PMC_17_ALC")]             public string? PMC_17_ALC { get; set; }
    [JsonPropertyName("PF_17_5_ALC")]            public string? PF_17_5_ALC { get; set; }
    [JsonPropertyName("PMC_17_5_ALC")]           public string? PMC_17_5_ALC { get; set; }
    [JsonPropertyName("PF_18_ALC")]              public string? PF_18_ALC { get; set; }
    [JsonPropertyName("PMC_18_ALC")]             public string? PMC_18_ALC { get; set; }
    [JsonPropertyName("NCM")]                    public string? NCM { get; set; }
    [JsonPropertyName("ID_TARJA")]               public string? ID_TARJA { get; set; }
    [JsonPropertyName("CLASSE_TERAPEUTICA")]     public string? CLASSE_TERAPEUTICA { get; set; }
    [JsonPropertyName("PORTARIA_344_98")]        public string? PORTARIA_344_98 { get; set; }
    [JsonPropertyName("PRODUTO_REFERENCIA")]     public string? PRODUTO_REFERENCIA { get; set; }
    [JsonPropertyName("CAS")]                    public string? CAS { get; set; }
    [JsonPropertyName("DCB")]                    public string? DCB { get; set; }
    [JsonPropertyName("ATC_CODE")]               public string? ATC_CODE { get; set; }
    [JsonPropertyName("CAP")]                    public string? CAP { get; set; }
    [JsonPropertyName("CONFAZ_87")]              public string? CONFAZ_87 { get; set; }
    [JsonPropertyName("TISS_TUSS")]              public string? TISS_TUSS { get; set; }
    [JsonPropertyName("CEST")]                   public string? CEST { get; set; }
    [JsonPropertyName("ID_FABRICANTE")]          public string? ID_FABRICANTE { get; set; }
    [JsonPropertyName("NOME_FABRICANTE")]        public string? NOME_FABRICANTE { get; set; }
    [JsonPropertyName("ID_LCCT")]                public string? ID_LCCT { get; set; }
    [JsonPropertyName("DESCRICAO_LISTA")]        public string? DESCRICAO_LISTA { get; set; }
    [JsonPropertyName("ID_REGIME_PRECO")]        public string? ID_REGIME_PRECO { get; set; }
    [JsonPropertyName("DESCRICAO_REGIME_PRECO")] public string? DESCRICAO_REGIME_PRECO { get; set; }
    [JsonPropertyName("ID_TIPO_PRODUTO")]        public string? ID_TIPO_PRODUTO { get; set; }
    [JsonPropertyName("DESCRICAO_TIPO_PRODUTO")] public string? DESCRICAO_TIPO_PRODUTO { get; set; }
    [JsonPropertyName("PF_19")]                  public string? PF_19 { get; set; }
    [JsonPropertyName("PMC_19")]                 public string? PMC_19 { get; set; }
    [JsonPropertyName("PF_19_5")]                public string? PF_19_5 { get; set; }
    [JsonPropertyName("PMC_19_5")]               public string? PMC_19_5 { get; set; }
    [JsonPropertyName("PF_19_ALC")]              public string? PF_19_ALC { get; set; }
    [JsonPropertyName("PMC_19_ALC")]             public string? PMC_19_ALC { get; set; }
    [JsonPropertyName("PF_19_5_ALC")]            public string? PF_19_5_ALC { get; set; }
    [JsonPropertyName("PMC_19_5_ALC")]           public string? PMC_19_5_ALC { get; set; }
    [JsonPropertyName("PF_20_ALC")]              public string? PF_20_ALC { get; set; }
    [JsonPropertyName("PMC_20_ALC")]             public string? PMC_20_ALC { get; set; }
    [JsonPropertyName("PF_20_5")]                public string? PF_20_5 { get; set; }
    [JsonPropertyName("PMC_20_5")]               public string? PMC_20_5 { get; set; }
    [JsonPropertyName("PF_21")]                  public string? PF_21 { get; set; }
    [JsonPropertyName("PMC_21")]                 public string? PMC_21 { get; set; }
    [JsonPropertyName("PF_22")]                  public string? PF_22 { get; set; }
    [JsonPropertyName("PMC_22")]                 public string? PMC_22 { get; set; }
    [JsonPropertyName("PF_22_5")]                public string? PF_22_5 { get; set; }
    [JsonPropertyName("PMC_22_5")]               public string? PMC_22_5 { get; set; }
    [JsonPropertyName("PF_23")]                  public string? PF_23 { get; set; }
    [JsonPropertyName("PMC_23")]                 public string? PMC_23 { get; set; }
}