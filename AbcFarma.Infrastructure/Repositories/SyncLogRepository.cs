using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AbcFarma.Domain.Entities;
using AbcFarma.Domain.Interfaces;
using AbcFarma.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AbcFarma.Infrastructure.Repositories;

public class SyncLogRepository : ISyncLogRepository
{
    private readonly AppDbContext _db;
    public SyncLogRepository(AppDbContext db) => _db = db;

    public async Task<SyncLog> CreateAsync(SyncLog log)
    {
        _db.SyncLogs.Add(log);
        await _db.SaveChangesAsync();
        return log;
    }

    public async Task UpdateAsync(SyncLog log)
    {
        _db.SyncLogs.Update(log);
        await _db.SaveChangesAsync();
    }

    public async Task<SyncLog?> GetLastAsync() =>
        await _db.SyncLogs
            .OrderByDescending(l => l.IniciadoEm)
            .FirstOrDefaultAsync();

    public async Task<IEnumerable<SyncLog>> GetRecentAsync(int count = 10) =>
        await _db.SyncLogs
            .OrderByDescending(l => l.IniciadoEm)
            .Take(count)
            .ToListAsync();
}