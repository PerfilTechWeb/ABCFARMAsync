using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using System.Text.Json;
using AbcFarma.Domain.Entities;
using AbcFarma.Domain.Interface;
using AbcFarma.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AbcFarma.Infrastructure.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly AppDbContext _db;
    public ProdutoRepository(AppDbContext db) => _db = db;

    // Propriedades comparáveis — exclui a chave e o timestamp automático
    private static readonly PropertyInfo[] _props = typeof(Produto)
        .GetProperties()
        .Where(p => p.Name != nameof(Produto.IdProduto) && p.Name != nameof(Produto.AtualizadoEm))
        .ToArray();

    public async Task<List<SyncAlteracao>> UpsertBatchAsync(IEnumerable<Produto> produtos)
    {
        var todasAlteracoes = new List<SyncAlteracao>();

        foreach (var batch in produtos.Chunk(500))
        {
            var ids = batch.Select(p => p.IdProduto).ToList();
            var existentes = await _db.Produtos
                .Where(p => ids.Contains(p.IdProduto))
                .ToDictionaryAsync(p => p.IdProduto);

            foreach (var p in batch)
            {
                if (existentes.TryGetValue(p.IdProduto, out var existing))
                {
                    var campos = DetectarCamposAlterados(existing, p);
                    if (campos.Count > 0)
                    {
                        _db.Entry(existing).CurrentValues.SetValues(p);
                        todasAlteracoes.Add(new SyncAlteracao
                        {
                            IdProduto   = p.IdProduto,
                            NomeProduto = p.Nome,
                            Tipo        = "Atualizado",
                            Alteracoes  = JsonSerializer.Serialize(campos)
                        });
                    }
                }
                else
                {
                    _db.Produtos.Add(p);
                    todasAlteracoes.Add(new SyncAlteracao
                    {
                        IdProduto   = p.IdProduto,
                        NomeProduto = p.Nome,
                        Tipo        = "Novo",
                        Alteracoes  = "[]"
                    });
                }
            }

            await _db.SaveChangesAsync();
            _db.ChangeTracker.Clear();
        }

        return todasAlteracoes;
    }

    public async Task<IEnumerable<Produto>> GetAllAsync(int page, int pageSize) =>
        await _db.Produtos
            .AsNoTracking()
            .OrderBy(p => p.IdProduto)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

    public async Task<int> CountAsync() =>
        await _db.Produtos.CountAsync();

    private static List<object> DetectarCamposAlterados(Produto antes, Produto depois)
    {
        var resultado = new List<object>();
        foreach (var prop in _props)
        {
            var valAntes  = prop.GetValue(antes)?.ToString();
            var valDepois = prop.GetValue(depois)?.ToString();
            if (valAntes != valDepois)
            {
                var nomeCampo = prop.GetCustomAttribute<ColumnAttribute>()?.Name ?? prop.Name;
                resultado.Add(new { campo = nomeCampo, antes = valAntes, depois = valDepois });
            }
        }
        return resultado;
    }
}
