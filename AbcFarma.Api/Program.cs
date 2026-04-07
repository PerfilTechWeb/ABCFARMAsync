using AbcFarma.Application.Services;
using AbcFarma.Domain.Interface;
using AbcFarma.Domain.Interfaces;
using AbcFarma.Infrastructure.Data;
using AbcFarma.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseMySql(
        builder.Configuration.GetConnectionString("MySQL"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("MySQL")!)));

builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddScoped<ISyncLogRepository, SyncLogRepository>();
builder.Services.AddScoped<IConfiguracaoRepository, ConfiguracaoRepository>();
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<SyncService>();

builder.Services.AddHttpClient("AbcFarma", client =>
{
    client.Timeout = TimeSpan.FromMinutes(10);
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    await AbcFarma.Infrastructure.Data.DbSeeder.SeedAsync(db);
}

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();