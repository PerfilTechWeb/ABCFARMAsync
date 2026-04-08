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
builder.Services.AddScoped<ISyncAlteracaoRepository, SyncAlteracaoRepository>();
builder.Services.AddScoped<SyncService>();

builder.Services.AddHttpClient("AbcFarma", client =>
{
    client.Timeout = TimeSpan.FromMinutes(10);
});

builder.Services.AddCors(opt => opt.AddDefaultPolicy(p =>
    p.WithOrigins("https://abcfarmafront.vercel.app")
     .AllowAnyHeader()
     .AllowAnyMethod()));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title       = "AbcFarma Sync API",
        Version     = "v1",
        Description = """
            API de sincronização e distribuição da tabela de preços ABC Farma.

            **Fluxo básico:**
            1. Cadastre as credenciais ABC Farma em `POST /api/configuracoes/credenciais`
            2. Dispare a sincronização em `POST /api/sync/executar`
            3. Consulte o histórico em `GET /api/status`
            4. Clientes externos consultam produtos em `POST /api/catalogo`
            """
    });

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    await AbcFarma.Infrastructure.Data.DbSeeder.SeedAsync(db);
}

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();