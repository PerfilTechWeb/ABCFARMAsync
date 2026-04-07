using System;
using System.Threading.Tasks;
using AbcFarma.Domain.Entities;
using AbcFarma.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AbcFarma.Api.Controllers;

[ApiController]
[Route("api/configuracoes")]
public class ConfiguracaoController : ControllerBase
{
    private readonly IConfiguracaoRepository _repo;
    public ConfiguracaoController(IConfiguracaoRepository repo) => _repo = repo;

    [HttpPost("credenciais")]
    public async Task<IActionResult> Salvar([FromBody] CredenciaisRequest request)
    {
        await _repo.SaveAsync(new Configuracao
        {
            CnpjCpf     = request.CnpjCpf,
            Senha       = request.Senha,
            CnpjSh      = request.CnpjSh,
            AtualizadoEm = DateTime.UtcNow
        });

        return Ok(new { mensagem = "Credenciais salvas com sucesso." });
    }

    [HttpGet("credenciais")]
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

public record CredenciaisRequest(string CnpjCpf, string Senha, string CnpjSh);
