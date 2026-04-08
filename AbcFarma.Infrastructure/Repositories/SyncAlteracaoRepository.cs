using AbcFarma.Domain.Entities;
using AbcFarma.Domain.Interfaces;
using AbcFarma.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AbcFarma.Infrastructure.Repositories;

public class SyncAlteracaoRepository : ISyncAlteracaoRepository
{
    private readonly AppDbContext _db;
    public SyncAlteracaoRepository(AppDbContext db) => _db = db;

    public async Task BulkInsertAsync(IEnumerable<SyncAlteracao> alteracoes)
    {
        _db.SyncAlteracoes.AddRange(alteracoes);
        await _db.SaveChangesAsync();
    }

    public async Task<IEnumerable<SyncAlteracao>> GetBySyncIdAsync(int syncId) =>
        await _db.SyncAlteracoes
            .AsNoTracking()
            .Where(a => a.SyncId == syncId)
            .OrderBy(a => a.IdProduto)
            .ToListAsync();
}
