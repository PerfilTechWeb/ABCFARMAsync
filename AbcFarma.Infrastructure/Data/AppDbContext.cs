using AbcFarma.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AbcFarma.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Produto>          Produtos          { get; set; }
    public DbSet<SyncLog>          SyncLogs          { get; set; }
    public DbSet<Configuracao>     Configuracoes     { get; set; }
    public DbSet<Cliente>          Clientes          { get; set; }
    public DbSet<SyncAlteracao>    SyncAlteracoes    { get; set; }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Produto>(e =>
        {
            e.HasKey(p => p.IdProduto);
            e.Property(p => p.IdProduto).ValueGeneratedNever();
        });

        mb.Entity<SyncLog>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.Id).ValueGeneratedOnAdd();
        });
    }
}