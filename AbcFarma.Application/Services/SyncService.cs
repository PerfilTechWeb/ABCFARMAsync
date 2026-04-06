using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using AbcFarma.Application.DTOs;
using AbcFarma.Application.Mappers;
using AbcFarma.Domain.Entities;
using AbcFarma.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using AbcFarma.Domain.Interface;

namespace AbcFarma.Application.Services;

public class SyncService
{
    private readonly IHttpClientFactory   _httpFactory;
    private readonly IProdutoRepository   _produtos;
    private readonly ISyncLogRepository   _logs;
    private readonly IConfiguration       _config;
    private readonly ILogger<SyncService> _logger;

    public SyncService(
        IHttpClientFactory   httpFactory,
        IProdutoRepository   produtos,
        ISyncLogRepository   logs,
        IConfiguration       config,
        ILogger<SyncService> logger)
    {
        _httpFactory = httpFactory;
        _produtos    = produtos;
        _logs        = logs;
        _config      = config;
        _logger      = logger;
    }

    public async Task<SyncResultDto> ExecutarAsync(string iniciadoPor)
    {
        var log = await _logs.CreateAsync(new SyncLog
        {
            IniciadoPor = iniciadoPor,
            Status      = "Em andamento"
        });

        var cnpjCpf = _config["AbcFarma:CnpjCpf"]!;
        var senha   = _config["AbcFarma:Senha"]!;
        var cnpjSh  = _config["AbcFarma:CnpjSh"]!;
        var baseUrl = _config["AbcFarma:BaseUrl"]!;

        int totalProdutos    = 0;
        int paginasConsumidas = 0;

        try
        {
            var client      = _httpFactory.CreateClient("AbcFarma");
            int pagina      = 1;
            int totalPaginas = 1;

            while (pagina <= totalPaginas)
            {
                _logger.LogInformation("Buscando página {Pagina}/{Total}", pagina, totalPaginas);

                var form = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["cnpj_cpf"] = cnpjCpf,
                    ["senha"]    = senha,
                    ["cnpj_sh"]  = cnpjSh,
                    ["pagina"]   = pagina.ToString()
                });

                var response = await client.PostAsync(baseUrl, form);
                response.EnsureSuccessStatusCode();

                var json    = await response.Content.ReadAsStringAsync();
                var payload = JsonSerializer.Deserialize<AbcFarmaResponse>(json)
                              ?? throw new Exception("Resposta inválida da ABC Farma.");

                if (json.Contains("\"status\":\"error\""))
                    throw new Exception($"ABC Farma retornou erro: {json}");

                totalPaginas = payload.TotalPaginas;

                var entidades = payload.Data.Select(ProdutoMapper.ToEntity).ToList();
                await _produtos.UpsertBatchAsync(entidades);

                totalProdutos    += entidades.Count;
                paginasConsumidas = pagina;
                pagina++;
            }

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