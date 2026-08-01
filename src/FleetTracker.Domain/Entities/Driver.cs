using System.Text.RegularExpressions;
using FleetTracker.Domain.Common;
using FleetTracker.Domain.Enums;
using FleetTracker.Domain.Exceptions;
using NetTopologySuite.Geometries;

namespace FleetTracker.Domain.Entities;

public class Driver : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string LicenseNumber { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public DriverStatus Status { get; private set; }

    // PostGIS Location Tracking
    public Point? CurrentLocation{ get; private set; }

    private Driver() { }

    public Driver(string name, string licenseNumber, string phone)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Driver name is required.");

        if (!Regex.IsMatch(licenseNumber, @"^[A-Z0-9-]{5,15}$"))
            throw new DomainException("License number format is invalid. Use 5-15 alphanumeric characters.");

        Name = name;
        LicenseNumber = licenseNumber;
        Phone = phone;
        Status = DriverStatus.Available;
    }

    public void UpdateLocation(double latitude, double longitude)
    {
        CurrentLocation = new Point(longitude, latitude) { SRID = 4326 };
    }

    public void AssignToTrip()
    {
        if (Status != DriverStatus.Available)
            throw new DomainException($"Driver {Name} is not available (Current status: {Status}).");
            
        Status = DriverStatus.OnTrip;
    }

    public void CompleteTrip()
    {
        if (Status != DriverStatus.OnTrip)
            throw new DomainException($"Driver {Name} is not currently on a trip.");
            
        Status = DriverStatus.Available;
    }

    public void MarkOffDuty()
    {
        if (Status == DriverStatus.OnTrip)
            throw new DomainException("Cannot mark driver off duty while on a trip.");
            
        Status = DriverStatus.OffDuty;
    }
}