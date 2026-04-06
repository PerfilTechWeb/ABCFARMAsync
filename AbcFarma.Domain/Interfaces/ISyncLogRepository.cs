using System.Collections.Generic;
using System.Threading.Tasks;
using AbcFarma.Domain.Entities;

namespace AbcFarma.Domain.Interfaces;

public interface ISyncLogRepository
{
    Task<SyncLog> CreateAsync(SyncLog log);
    Task UpdateAsync(SyncLog log);
    Task<SyncLog?> GetLastAsync();
    Task<IEnumerable<SyncLog>> GetRecentAsync(int count = 10);
}