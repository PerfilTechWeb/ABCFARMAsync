using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbcFarma.Domain.Entities;

[Table("sync_alteracoes")]
public class SyncAlteracao
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("sync_id")]
    public int SyncId { get; set; }

    [Column("id_produto", TypeName = "decimal(9,0)")]
    public decimal IdProduto { get; set; }

    [Column("nome_produto")][MaxLength(50)]
    public string? NomeProduto { get; set; }

    [Column("tipo")][MaxLength(20)]
    public string Tipo { get; set; } = ""; // "Novo" ou "Atualizado"

    // JSON: [{campo, antes, depois}, ...]
    [Column("alteracoes", TypeName = "text")]
    public string Alteracoes { get; set; } = "[]";
}
