using AbcFarma.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace AbcFarma.Api.Controllers;

/// <summary>
/// Operações de sincronização com o Webservice ABC Farma.
/// </summary>
[ApiController]
[Route("api/sync")]
[Tags("Sincronização")]
public class SyncController : ControllerBase
{
    private readonly SyncService _sync;
    public SyncController(SyncService sync) => _sync = sync;

    /// <summary>
    /// Executa a sincronização completa com o Webservice ABC Farma.
    /// Busca todos os produtos paginados e salva no banco de dados.
    /// As credenciais devem estar cadastradas previamente em <c>POST /api/configuracoes/credenciais</c>.
    /// </summary>
    /// <remarks>
    /// A operação pode levar vários minutos dependendo do volume de dados.
    /// Consome uma das 6 chamadas mensais disponíveis na API ABC Farma.
    /// </remarks>
    [HttpPost("executar")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(object), 500)]
    public async Task<IActionResult> Executar([FromQuery] string admin = "admin")
    {
        var resultado = await _sync.ExecutarAsync(admin);
        return resultado.Status == "Sucesso"
            ? Ok(resultado)
            : StatusCode(500, resultado);
    }

    /// <summary>
    /// Executa uma sincronização de teste usando o endpoint de exemplo público da ABC Farma.
    /// Não requer credenciais e não consome o limite mensal de 6 chamadas.
    /// Útil para validar conectividade e estrutura dos dados.
    /// </summary>
    [HttpPost("teste")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(object), 500)]
    public async Task<IActionResult> Teste([FromQuery] string admin = "admin")
    {
        var resultado = await _sync.ExecutarTesteAsync(admin);
        return resultado.Status == "Sucesso"
            ? Ok(resultado)
            : StatusCode(500, resultado);
    }
}
