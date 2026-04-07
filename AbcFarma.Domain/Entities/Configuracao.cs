using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbcFarma.Domain.Entities;

[Table("configuracoes")]
public class Configuracao
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("cnpj_cpf")][MaxLength(20)]
    public string CnpjCpf { get; set; } = "";

    [Column("senha")][MaxLength(255)]
    public string Senha { get; set; } = "";

    [Column("cnpj_sh")][MaxLength(20)]
    public string CnpjSh { get; set; } = "";

    [Column("atualizado_em")]
    public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;
}
