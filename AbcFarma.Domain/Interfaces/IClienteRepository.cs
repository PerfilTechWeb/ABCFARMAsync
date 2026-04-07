using System.Collections.Generic;
using System.Threading.Tasks;
using AbcFarma.Domain.Entities;

namespace AbcFarma.Domain.Interfaces;

public interface IClienteRepository
{
    Task<Cliente?> AutenticarAsync(string cnpjCpf);
    Task<Cliente> CriarAsync(Cliente cliente);
    Task<IEnumerable<Cliente>> ListarAsync();
}
