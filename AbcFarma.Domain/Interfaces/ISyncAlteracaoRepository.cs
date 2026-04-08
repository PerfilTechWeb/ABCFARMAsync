using AbcFarma.Domain.Entities;

namespace AbcFarma.Domain.Interfaces;

public interface ISyncAlteracaoRepository
{
    Task BulkInsertAsync(IEnumerable<SyncAlteracao> alteracoes);
    Task<IEnumerable<SyncAlteracao>> GetBySyncIdAsync(int syncId);
}
