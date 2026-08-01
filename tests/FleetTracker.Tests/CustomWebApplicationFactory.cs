using System;
using System.Linq;
using System.Threading.Tasks;
using FleetTracker.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using Xunit;

namespace FleetTracker.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgreSqlContainer = new PostgreSqlBuilder()
        .WithImage("postgis/postgis:16-3.4")
        .WithDatabase("fleettracker_test")
        .WithUsername("test_user")
        .WithPassword("test_password")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // 1. Remove the existing DbContext registration
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<FleetDbContext>));
            if (descriptor != null) services.Remove(descriptor);

            // 2. Add the Testcontainer DbContext
            services.AddDbContext<FleetDbContext>(options =>
                options.UseNpgsql(_postgreSqlContainer.GetConnectionString(), 
                    npgsql => npgsql.UseNetTopologySuite()));

            // 3. Ensure the database is created and migrations are applied
            using var scope = services.BuildServiceProvider().CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<FleetDbContext>();
            db.Database.EnsureDeleted();
            db.Database.Migrate();

            // 4. Bypass JWT Authentication for tests
            services.AddAuthentication("TestScheme")
                .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, TestAuthHandler>("TestScheme", options => { });
        });
    }

    public async Task InitializeAsync()
    {
        await _postgreSqlContainer.StartAsync();
    }

    public new async Task DisposeAsync()
    {
        await _postgreSqlContainer.DisposeAsync();
    }
}