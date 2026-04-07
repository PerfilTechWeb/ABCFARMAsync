using AbcFarma.Domain.Entities;
using AbcFarma.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AbcFarma.Api.Controllers;

/// <summary>
/// Gerenciamento das credenciais de acesso ao Webservice ABC Farma.
/// </summary>
[ApiController]
[Route("api/configuracoes")]
[Tags("Configurações")]
public class ConfiguracaoController : ControllerBase
{
    private readonly IConfiguracaoRepository _repo;
    public ConfiguracaoController(IConfiguracaoRepository repo) => _repo = repo;

    /// <summary>
    /// Salva ou atualiza as credenciais de acesso ao Webservice ABC Farma.
    /// </summary>
    /// <remarks>
    /// Campos obrigatórios para autenticação na ABC Farma:
    /// - <b>cnpjCpf</b>: CNPJ ou CPF do estabelecimento
    /// - <b>senha</b>: senha de acesso
    /// - <b>cnpjSh</b>: CNPJ do software house
    /// </remarks>
    [HttpPost("credenciais")]
    [ProducesResponseType(typeof(object), 200)]
    public async Task<IActionResult> Salvar([FromBody] CredenciaisRequest request)
    {
        await _repo.SaveAsync(new Configuracao
        {
            CnpjCpf      = request.CnpjCpf,
            Senha        = request.Senha,
            CnpjSh       = request.CnpjSh,
            AtualizadoEm = DateTime.UtcNow
        });

        return Ok(new { mensagem = "Credenciais salvas com sucesso." });
    }

    /// <summary>
    /// Retorna as credenciais configuradas atualmente.
    /// A senha não é retornada — apenas um indicador se está preenchida.
    /// </summary>
    [HttpGet("credenciais")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(object), 404)]
    public async Task<IActionResult> Obter()
    {
        var config = await _repo.GetAsync();
        if (config is null)
            return NotFound(new { mensagem = "Nenhuma credencial configurada." });

        return Ok(new
        {
            config.CnpjCpf,
            config.CnpjSh,
            config.AtualizadoEm,
            senhaConfigurada = !string.IsNullOrEmpty(config.Senha)
        });
    }
}

/// <summary>Dados de credencial para o Webservice ABC Farma.</summary>
/// <param name="CnpjCpf">CNPJ ou CPF do estabelecimento.</param>
/// <param name="Senha">Senha de acesso.</param>
/// <param name="CnpjSh">CNPJ do software house.</param>
public record CredenciaisRequest(string CnpjCpf, string Senha, string CnpjSh);
