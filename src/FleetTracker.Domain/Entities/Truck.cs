using FleetTracker.Domain.Common;
using FleetTracker.Domain.Enums;
using FleetTracker.Domain.Exceptions;
using NetTopologySuite.Geometries;

namespace FleetTracker.Domain.Entities;

public class Truck : BaseEntity
{
    public string Vin { get; private set; } = string.Empty;
    public string LicensePlate { get; private set; } = string.Empty;
    public string Model { get; private set; } = string.Empty;
    public int CapacityKg { get; private set; }
    public TruckStatus Status { get; private set; }

    // PostGIS Location tracking
    public Point? CurrentLocation { get; private set; }

    // Parameterless Constructor
    private Truck() { }

    public Truck(string vin, string licensePlate, string model, int capacityKg)
    {
        if (string.IsNullOrWhiteSpace(vin) || vin.Length != 17)
            throw new DomainException("VIN must be exactly 17 characters long.");

        Vin = vin;
        LicensePlate = licensePlate;
        Model = model;
        CapacityKg = capacityKg;
        Status = TruckStatus.Idle;
    }

    public void UpdateLocation(double latitude, double longitude)
    {
        // NTS uses X = Longitude, Y = Latitude
        CurrentLocation = new Point(longitude, latitude) { SRID = 4326 };
    }

    public void SendToMaintenance()
    {
        if (Status == TruckStatus.InTransit)
            throw new DomainException("Cannot send a truck to maintenance while it is in transit.");
        
        Status = TruckStatus.Maintenance;
    }

    public void MarkBroken()
    {
        Status = TruckStatus.Broken;
    }

    public void MarkIdle()
    {
        if (Status == TruckStatus.InTransit)
            throw new DomainException("Cannot mark a truck as idle while it is in transit.");
        
        Status = TruckStatus.Idle;
    }

    // Internal Method used by Order logic
    internal void MarkInTransit()
    {
        if (Status == TruckStatus.Broken || Status == TruckStatus.Maintenance)
            throw new DomainException($"Truck {LicensePlate} is not operational.");
        
        Status = TruckStatus.InTransit;
    }
}