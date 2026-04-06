using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AbcFarma.Domain.Entities;
using AbcFarma.Domain.Interfaces;
using AbcFarma.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using AbcFarma.Domain.Interface;

namespace AbcFarma.Infrastructure.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly AppDbContext _db;
    public ProdutoRepository(AppDbContext db) => _db = db;

    public async Task UpsertBatchAsync(IEnumerable<Produto> produtos)
    {
        foreach (var batch in produtos.Chunk(500))
        {
            foreach (var p in batch)
            {
                var existing = await _db.Produtos.FindAsync(p.IdProduto);
                if (existing is null)
                    _db.Produtos.Add(p);
                else
                    _db.Entry(existing).CurrentValues.SetValues(p);
            }
            await _db.SaveChangesAsync();
            _db.ChangeTracker.Clear();
        }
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
}