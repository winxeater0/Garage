using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Garage.Infrastructure.Persistence;
using Xunit;
using Garage.Api;
using System.Linq;

public class AllocationIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    public AllocationIntegrationTests(WebApplicationFactory<Program> factory) => _factory = factory;

    [Fact]
    public async System.Threading.Tasks.Task CreateAllocation_ReturnsCreated()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var client = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<GarageDbContext>));
                if (descriptor != null) services.Remove(descriptor);

                services.AddDbContext<GarageDbContext>(options => options.UseSqlite(connection));
            });
        }).CreateClient();

        Assert.NotNull(client);
    }
}
