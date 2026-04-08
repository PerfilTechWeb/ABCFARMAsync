using System.Text;
using System.Text.Json;
using AbcFarma.Application.Services;
using AbcFarma.Domain.Interfaces;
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
    private readonly SyncService                _sync;
    private readonly IServiceScopeFactory       _scopeFactory;
    private readonly ISyncAlteracaoRepository   _alteracoes;

    public SyncController(SyncService sync, IServiceScopeFactory scopeFactory, ISyncAlteracaoRepository alteracoes)
    {
        _sync         = sync;
        _scopeFactory = scopeFactory;
        _alteracoes   = alteracoes;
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
    /// Gera um CSV com todas as alterações detectadas em uma sincronização específica.
    /// Cada linha representa um campo alterado: ID_PRODUTO;NOME;TIPO;CAMPO;VALOR_ANTERIOR;VALOR_NOVO.
    /// Para produtos novos, CAMPO/VALOR_ANTERIOR/VALOR_NOVO ficam em branco.
    /// </summary>
    [HttpGet("{syncId}/relatorio.csv")]
    [Produces("text/csv")]
    [ProducesResponseType(typeof(FileResult), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> RelatorioCsv(int syncId)
    {
        var alteracoes = (await _alteracoes.GetBySyncIdAsync(syncId)).ToList();

        if (alteracoes.Count == 0)
            return NotFound(new { mensagem = $"Nenhuma alteração encontrada para o sync {syncId}." });

        var sb = new StringBuilder();
        sb.AppendLine("ID_PRODUTO;NOME;TIPO;CAMPO;VALOR_ANTERIOR;VALOR_NOVO");

        foreach (var alt in alteracoes)
        {
            if (alt.Tipo == "Novo")
            {
                sb.AppendLine($"{alt.IdProduto};{EscapeCsv(alt.NomeProduto)};Novo;;;");
                continue;
            }

            var campos = JsonSerializer.Deserialize<List<CampoAlteradoDto>>(alt.Alteracoes)
                         ?? [];

            foreach (var c in campos)
                sb.AppendLine($"{alt.IdProduto};{EscapeCsv(alt.NomeProduto)};Atualizado;{c.Campo};{EscapeCsv(c.Antes)};{EscapeCsv(c.Depois)}");
        }

        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv", $"sync_{syncId}_relatorio.csv");
    }

    private static string EscapeCsv(string? valor)
    {
        if (string.IsNullOrEmpty(valor)) return "";
        return valor.Contains(';') || valor.Contains('"') || valor.Contains('\n')
            ? $"\"{valor.Replace("\"", "\"\"")}\""
            : valor;
    }

    private sealed record CampoAlteradoDto(string Campo, string? Antes, string? Depois);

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
