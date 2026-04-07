using System.Threading.Tasks;
using AbcFarma.Domain.Entities;
using AbcFarma.Domain.Interfaces;
using AbcFarma.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AbcFarma.Infrastructure.Repositories;

public class ConfiguracaoRepository : IConfiguracaoRepository
{
    private readonly AppDbContext _db;
    public ConfiguracaoRepository(AppDbContext db) => _db = db;

    public async Task<Configuracao?> GetAsync() =>
        await _db.Configuracoes.FirstOrDefaultAsync();

    public async Task SaveAsync(Configuracao configuracao)
    {
        var existing = await _db.Configuracoes.FirstOrDefaultAsync();
        if (existing is null)
            _db.Configuracoes.Add(configuracao);
        else
        {
            existing.CnpjCpf    = configuracao.CnpjCpf;
            existing.Senha      = configuracao.Senha;
            existing.CnpjSh     = configuracao.CnpjSh;
            existing.AtualizadoEm = configuracao.AtualizadoEm;
        }
        await _db.SaveChangesAsync();
    }
}
