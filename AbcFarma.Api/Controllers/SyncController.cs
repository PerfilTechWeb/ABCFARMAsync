using System.Threading.Tasks;
using AbcFarma.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace AbcFarma.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SyncController : ControllerBase
{
    private readonly SyncService _sync;
    public SyncController(SyncService sync) => _sync = sync;

    [HttpPost("executar")]
    public async Task<IActionResult> Executar([FromQuery] string admin = "admin")
    {
        var resultado = await _sync.ExecutarAsync(admin);
        return resultado.Status == "Sucesso"
            ? Ok(resultado)
            : StatusCode(500, resultado);
    }

    /// <summary>
    /// Executa a sincronização usando o endpoint de exemplo público da ABC Farma.
    /// Não requer credenciais e não consome o limite mensal de 6 chamadas.
    /// </summary>
    [HttpPost("teste")]
    public async Task<IActionResult> Teste([FromQuery] string admin = "admin")
    {
        var resultado = await _sync.ExecutarTesteAsync(admin);
        return resultado.Status == "Sucesso"
            ? Ok(resultado)
            : StatusCode(500, resultado);
    }
}