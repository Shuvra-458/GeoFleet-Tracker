using System;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FluentAssertions;
using FleetTracker.Application.Features.Trucks.Commands.CreateTruck;
using FleetTracker.Domain.Enums;
using FleetTracker.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace FleetTracker.Tests;

public class TruckIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public TruckIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [Fact]
    public async Task PostTruck_ShouldCreateTruckInDatabase()
    {
        // Arrange
        var command = new CreateTruckCommand
        {
            Vin = "INTEGTEST12345678", // 17 chars
            LicensePlate = "TEST-999",
            Model = "Integration Truck",
            CapacityKg = 10000
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/trucks", command);

        // Assert HTTP Response
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var truckId = await response.Content.ReadFromJsonAsync<Guid>();
        truckId.Should().NotBeEmpty();

        // Assert Database State
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<FleetDbContext>();
        
        var dbTruck = await db.Trucks.FirstOrDefaultAsync(t => t.Id == truckId);
        
        dbTruck.Should().NotBeNull();
        dbTruck!.LicensePlate.Should().Be("TEST-999");
        dbTruck.Status.Should().Be(TruckStatus.Idle);
    }
}