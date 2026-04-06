using System.Collections.Generic;
using System.Threading.Tasks;
using AbcFarma.Domain.Entities;

namespace AbcFarma.Domain.Interface;

public interface IProdutoRepository
{
    Task UpsertBatchAsync(IEnumerable<Produto> produtos);
    Task<IEnumerable<Produto>> GetAllAsync(int page, int pageSize);
    Task<int> CountAsync();
}