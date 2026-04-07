using System.Threading.Tasks;

namespace AbcFarma.Infrastructure.Data;

public static class DbSeeder
{
    public static Task SeedAsync(AppDbContext db) => Task.CompletedTask;
}
