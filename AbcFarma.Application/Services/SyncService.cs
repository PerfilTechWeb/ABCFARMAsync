using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using AbcFarma.Application.DTOs;
using AbcFarma.Application.Mappers;
using AbcFarma.Domain.Entities;
using AbcFarma.Domain.Interface;
using AbcFarma.Domain.Interfaces;
using AbcFarma.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AbcFarma.Application.Services;

public class SyncService
{
    private readonly IHttpClientFactory        _httpFactory;
    private readonly IProdutoRepository        _produtos;
    private readonly ISyncLogRepository        _logs;
    private readonly IConfiguracaoRepository   _configuracoes;
    private readonly ISyncAlteracaoRepository  _alteracoes;
    private readonly IConfiguration            _config;
    private readonly ILogger<SyncService>      _logger;

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    public SyncService(
        IHttpClientFactory        httpFactory,
        IProdutoRepository        produtos,
        ISyncLogRepository        logs,
        IConfiguracaoRepository   configuracoes,
        ISyncAlteracaoRepository  alteracoes,
        IConfiguration            config,
        ILogger<SyncService>      logger)
    {
        _httpFactory   = httpFactory;
        _produtos      = produtos;
        _logs          = logs;
        _configuracoes = configuracoes;
        _alteracoes    = alteracoes;
        _config        = config;
        _logger        = logger;
    }

    public async Task<SyncResultDto> ExecutarTesteAsync(string iniciadoPor)
    {
        var log = await _logs.CreateAsync(new SyncLog
        {
            IniciadoPor = iniciadoPor,
            Status      = "Em andamento"
        });

        var exemploUrl = _config["AbcFarma:ExemploUrl"]
                         ?? "https://webserviceabcfarma.org.br/webservice/exemplo/2025";

        try
        {
            var client = _httpFactory.CreateClient("AbcFarma");
            var json   = await client.GetStringAsync(exemploUrl);

            if (json.Contains("\"status\":\"error\"") || json.Contains("\"status\": \"error\""))
                throw new Exception($"ABC Farma retornou erro: {json}");

            var payload = JsonSerializer.Deserialize<AbcFarmaResponse>(json, _jsonOptions)
                          ?? throw new Exception("Resposta inválida do endpoint de exemplo.");

            var entidades  = payload.Data.Select(ProdutoMapper.ToEntity).ToList();
            var alteracoes = await _produtos.UpsertBatchAsync(entidades);
            alteracoes.ForEach(a => a.SyncId = log.Id);
            await _alteracoes.BulkInsertAsync(alteracoes);

            log.Status            = "Sucesso";
            log.TotalProdutos     = entidades.Count;
            log.PaginasConsumidas = 1;
            log.FinalizadoEm      = DateTime.UtcNow;

            _logger.LogInformation("Teste concluído: {Total} produtos importados do endpoint de exemplo.", entidades.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro durante sincronização de teste");
            log.Status       = "Erro";
            log.MensagemErro = ex.Message[..Math.Min(ex.Message.Length, 1000)];
            log.FinalizadoEm = DateTime.UtcNow;
        }
        finally
        {
            await _logs.UpdateAsync(log);
        }

        return new SyncResultDto(
            log.Id, log.Status, log.TotalProdutos,
            log.PaginasConsumidas, log.IniciadoEm,
            log.FinalizadoEm, log.MensagemErro
        );
    }

    public async Task<SyncResultDto> ExecutarAsync(string iniciadoPor)
    {
        var log = await _logs.CreateAsync(new SyncLog
        {
            IniciadoPor = iniciadoPor,
            Status      = "Em andamento"
        });

        try
        {
            var cred = await _configuracoes.GetAsync()
                       ?? throw new Exception("Credenciais não configuradas. Acesse /api/configuracoes/credenciais para configurar.");

            var baseUrl = _config["AbcFarma:BaseUrl"]
                          ?? "https://webserviceabcfarma.org.br/webservice/";

            var client       = _httpFactory.CreateClient("AbcFarma");
            int pagina       = 1;
            int totalPaginas = 1;
            int totalProdutos    = 0;
            int paginasConsumidas = 0;
            var todasAlteracoes = new List<SyncAlteracao>();

            while (pagina <= totalPaginas)
            {
                _logger.LogInformation("Buscando página {Pagina}/{Total}", pagina, totalPaginas);

                var form = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["cnpj_cpf"] = cred.CnpjCpf,
                    ["senha"]    = cred.Senha,
                    ["cnpj_sh"]  = cred.CnpjSh,
                    ["pagina"]   = pagina.ToString()
                });

                var response = await client.PostAsync(baseUrl, form);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();

                if (json.Contains("\"status\":\"error\"") || json.Contains("\"status\": \"error\""))
                    throw new Exception($"ABC Farma retornou erro: {json}");

                var payload = JsonSerializer.Deserialize<AbcFarmaResponse>(json, _jsonOptions)
                              ?? throw new Exception("Resposta inválida da ABC Farma.");

                totalPaginas = payload.TotalPaginas;

                var entidades  = payload.Data.Select(ProdutoMapper.ToEntity).ToList();
                var alteracoes = await _produtos.UpsertBatchAsync(entidades);
                todasAlteracoes.AddRange(alteracoes);

                totalProdutos     += entidades.Count;
                paginasConsumidas  = pagina;
                pagina++;
            }

            todasAlteracoes.ForEach(a => a.SyncId = log.Id);
            await _alteracoes.BulkInsertAsync(todasAlteracoes);

            log.Status            = "Sucesso";
            log.TotalProdutos     = totalProdutos;
            log.PaginasConsumidas = paginasConsumidas;
            log.FinalizadoEm      = DateTime.UtcNow;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro durante sincronização");
            log.Status       = "Erro";
            log.MensagemErro = ex.Message[..Math.Min(ex.Message.Length, 1000)];
            log.FinalizadoEm = DateTime.UtcNow;
        }
        finally
        {
            await _logs.UpdateAsync(log);
        }

        return new SyncResultDto(
            log.Id, log.Status, log.TotalProdutos,
            log.PaginasConsumidas, log.IniciadoEm,
            log.FinalizadoEm, log.MensagemErro
        );
    }
}
