using AbcFarma.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AbcFarma.Api.Controllers;

/// <summary>
/// Histórico de execuções de sincronização.
/// </summary>
[ApiController]
[Route("api/status")]
[Tags("Status")]
public class StatusController : ControllerBase
{
    private readonly ISyncLogRepository _logs;
    public StatusController(ISyncLogRepository logs) => _logs = logs;

    /// <summary>
    /// Retorna os últimos registros de sincronização.
    /// Inclui data, duração, quantidade de produtos processados e status (Sucesso/Erro).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(object), 200)]
    public async Task<IActionResult> Get()
    {
        var logs = await _logs.GetRecentAsync(10);
        return Ok(logs);
    }
}
