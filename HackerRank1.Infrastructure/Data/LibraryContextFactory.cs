using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace HackerRank1.Infrastructure.Data;

public sealed class LibraryContextFactory : IDesignTimeDbContextFactory<LibraryContext>
{
    public LibraryContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<LibraryContext>()
            .UseNpgsql(
                "Host=localhost;Database=postgres;Username=postgres",
                npgsql => npgsql.MigrationsAssembly(typeof(LibraryContext).Assembly.FullName))
            .Options;

        return new LibraryContext(options);
    }
}