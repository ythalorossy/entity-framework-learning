using Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Tests.EndToEnd.Api;

/// <summary>
///     Boots the real API pipeline (routing, controllers, MediatR, global exception middleware)
/// against an in-memory EF Core database instead of the hardcoded SQL Server connection.
/// </summary>
public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
{
    private readonly string _databaseName = $"ApiTestDatabase_{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureServices(services =>
        {
            // Drop the SQL Server registration so no test ever touches a real database.
            var dbContextDescriptors = services
                .Where(d => d.ServiceType == typeof(DbContextOptions<DataDbContext>)
                            || d.ServiceType == typeof(DbContextOptions)
                            || (d.ServiceType.FullName?.StartsWith("Microsoft.EntityFrameworkCore.Infrastructure.IDbContextOptionsConfiguration") == true))
                .ToList();

            foreach (var descriptor in dbContextDescriptors)
                services.Remove(descriptor);

            services.AddDbContext<DataDbContext>(options => options.UseInMemoryDatabase(_databaseName));
        });
    }
}
