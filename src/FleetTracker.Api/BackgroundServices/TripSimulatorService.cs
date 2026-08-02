using System.Threading.Channels;
using FleetTracker.Api.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace FleetTracker.Api.BackgroundServices;

public record TripDetails(Guid OrderId, string Destination, double StartLat, double StartLng, double EndLat, double EndLng);

public interface ITripQueue
{
    Channel<TripDetails> TripChannel { get; }
}

public class TripQueue : ITripQueue
{
    public Channel<TripDetails> TripChannel { get; } = Channel.CreateUnbounded<TripDetails>();
}

public class TripSimulatorService : BackgroundService
{
    private readonly ITripQueue _tripQueue;
    private readonly IHubContext<TrackingHub> _hubContext;
    private readonly ILogger<TripSimulatorService> _logger;

    public TripSimulatorService(ITripQueue tripQueue, IHubContext<TrackingHub> hubContext, ILogger<TripSimulatorService> logger)
    {
        _tripQueue = tripQueue;
        _hubContext = hubContext;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("🚚 Trip Simulator Service started and listening to the queue.");

        await foreach (var trip in _tripQueue.TripChannel.Reader.ReadAllAsync(stoppingToken))
        {
            _logger.LogInformation("✅ Trip picked up from queue for Order: {OrderId}. Starting simulation...", trip.OrderId);
            _ = Task.Run(() => SimulateTripAsync(trip, stoppingToken), stoppingToken);
        }
    }

    private async Task SimulateTripAsync(TripDetails trip, CancellationToken stoppingToken)
    {
        try
        {
            int steps = 20;

            for (int i = 0; i <= steps; i++)
            {
                if (stoppingToken.IsCancellationRequested) break;

                double currentLat = trip.StartLat + (trip.EndLat - trip.StartLat) * ((double)i / steps);
                double currentLng = trip.StartLng + (trip.EndLng - trip.StartLng) * ((double)i / steps);

                var payload = new
                {
                    OrderId = trip.OrderId,
                    Latitude = currentLat,
                    Longitude = currentLng,
                    Progress = $"{i * 5}%",
                    Destination = trip.Destination
                };

                _logger.LogInformation("📡 Broadcasting location: Lat={Lat}, Lng={Lng}", currentLat, currentLng);
                await _hubContext.Clients.All.SendAsync("ReceiveTruckLocation", payload, stoppingToken);
                
                await Task.Delay(1000, stoppingToken);
            }

            _logger.LogInformation("🏁 Trip completed for Order: {OrderId}", trip.OrderId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error during trip simulation for Order: {OrderId}", trip.OrderId);
        }
    }
}