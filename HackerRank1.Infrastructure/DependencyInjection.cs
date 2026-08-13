using HackerRank1.Application.Interfaces;
using HackerRank1.Infrastructure.Data;
using HackerRank1.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace HackerRank1.Infrastructure;

public static class DependencyInjection { public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration) { services.AddDbContextPool<LibraryContext>(options => options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"), n => { n.MigrationsAssembly(typeof(LibraryContext).Assembly.FullName); n.EnableRetryOnFailure(1, TimeSpan.FromSeconds(5), null); })); return services.AddScoped<ILibraryRepository, LibraryRepository>().AddScoped<IBookRepository, BookRepository>(); } }