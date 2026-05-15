using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using TollSystem.Infrastructure.Data;

namespace TollSystem.Infrastructure.Data;

public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("Data Source=tollsystem.db;Cache=Shared")
            .Options;

        return new AppDbContext(options);
    }
}
