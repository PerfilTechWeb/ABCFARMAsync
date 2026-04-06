using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbcFarma.Domain.Entities;

[Table("sync_logs")]
public class SyncLog
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("iniciado_em")]
    public DateTime IniciadoEm { get; set; } = DateTime.UtcNow;

    [Column("finalizado_em")]
    public DateTime? FinalizadoEm { get; set; }

    [Column("total_produtos")]
    public int? TotalProdutos { get; set; }

    [Column("paginas_consumidas")]
    public int? PaginasConsumidas { get; set; }

    [Column("status")][MaxLength(20)]
    public string Status { get; set; } = "Em andamento";

    [Column("mensagem_erro")][MaxLength(1000)]
    public string? MensagemErro { get; set; }

    [Column("iniciado_por")][MaxLength(100)]
    public string? IniciadoPor { get; set; }
}