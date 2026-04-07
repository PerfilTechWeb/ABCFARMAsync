using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbcFarma.Domain.Entities;

[Table("clientes")]
public class Cliente
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("nome")][MaxLength(100)]
    public string Nome { get; set; } = "";

    [Column("cnpj_cpf")][MaxLength(20)]
    public string CnpjCpf { get; set; } = "";

    [Column("ativo")]
    public bool Ativo { get; set; } = true;

    [Column("criado_em")]
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
