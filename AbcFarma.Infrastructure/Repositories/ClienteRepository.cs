using System.Collections.Generic;
using System.Threading.Tasks;
using AbcFarma.Domain.Entities;
using AbcFarma.Domain.Interfaces;
using AbcFarma.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AbcFarma.Infrastructure.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly AppDbContext _db;
    public ClienteRepository(AppDbContext db) => _db = db;

    private static string Normalizar(string v) => System.Text.RegularExpressions.Regex.Replace(v, @"\D", "");

    public async Task<Cliente?> AutenticarAsync(string cnpjCpf)
    {
        var normalizado = Normalizar(cnpjCpf);
        var clientes = await _db.Clientes.Where(c => c.Ativo).ToListAsync();
        return clientes.FirstOrDefault(c => Normalizar(c.CnpjCpf) == normalizado);
    }

    public async Task<Cliente> CriarAsync(Cliente cliente)
    {
        _db.Clientes.Add(cliente);
        await _db.SaveChangesAsync();
        return cliente;
    }

    public async Task<IEnumerable<Cliente>> ListarAsync() =>
        await _db.Clientes.AsNoTracking().ToListAsync();
}
