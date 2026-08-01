using FluentValidation;

namespace FleetTracker.Application.Features.Orders.Commands.AssignDriverToTruck;

public class AssignDriverToTruckCommandValidator : AbstractValidator<AssignDriverToTruckCommand>
{
    public AssignDriverToTruckCommandValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("Order ID is required.");
        
        RuleFor(x => x.TruckId)
            .NotEmpty().WithMessage("Truck ID is required.");
        
        RuleFor(x => x.DriverId)
            .NotEmpty().WithMessage("Driver ID is required.");
    }
}
