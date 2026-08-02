using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using FleetTracker.Application.Interfaces;

namespace FleetTracker.Infrastructure.Services;

public class GeocodingService : IGeocodingService
{
    private readonly HttpClient _httpClient;

    public GeocodingService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        
        // User agent header to identify the application
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("FleetTracker/1.0");
    }

    public async Task<(double Latitude, double Longitude)?> GetCoordinatesAsync(string address)
    {
        var url = $"https://nominatim.openstreetmap.org/search?q={Uri.EscapeDataString(address)}&format=json&limit=1";

        var response = await _httpClient.GetAsync(url);
        if (!response.IsSuccessStatusCode) return null;

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        if (doc.RootElement.GetArrayLength() == 0) return null;

        var firstResult = doc.RootElement[0];
        double lat = double.Parse(firstResult.GetProperty("lat").GetString()!);
        double lon = double.Parse(firstResult.GetProperty("lon").GetString()!);

        return (lat, lon);

    }
}