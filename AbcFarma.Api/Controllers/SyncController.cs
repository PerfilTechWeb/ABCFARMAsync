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
    private readonly IServiceScopeFactory _scopeFactory;

    public SyncController(SyncService sync, IServiceScopeFactory scopeFactory)
    {
        _sync         = sync;
        _scopeFactory = scopeFactory;
    }

    /// <summary>
    /// Dispara a sincronização completa em background e retorna imediatamente.
    /// Acompanhe o progresso em <c>GET /api/status</c>.
    /// </summary>
    /// <remarks>
    /// A operação roda em background e pode levar vários minutos.
    /// Consome uma das 6 chamadas mensais disponíveis na API ABC Farma.
    /// As credenciais devem estar cadastradas em <c>POST /api/configuracoes/credenciais</c>.
    /// </remarks>
    [HttpPost("executar")]
    [ProducesResponseType(typeof(object), 202)]
    public IActionResult Executar([FromQuery] string admin = "admin")
    {
        _ = Task.Run(async () =>
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var syncService = scope.ServiceProvider.GetRequiredService<SyncService>();
            await syncService.ExecutarAsync(admin);
        });

        return Accepted(new { mensagem = "Sincronização iniciada em background. Acompanhe em GET /api/status." });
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
