using System.Threading.Tasks;
using AbcFarma.Domain.Entities;

namespace AbcFarma.Domain.Interfaces;

public interface IConfiguracaoRepository
{
    Task<Configuracao?> GetAsync();
    Task SaveAsync(Configuracao configuracao);
}
