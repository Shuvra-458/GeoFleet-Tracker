using FleetTracker.Application.Interfaces;
using FleetTracker.Domain.Entities;
using MediatR;

namespace FleetTracker.Application.Features.Drivers.Commands.CreateDriver;

public record CreateDriverCommand : IRequest<Guid>
{
    public string Name { get; init; } = string.Empty;
    public string LicenseNumber { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
}

public class CreateDriverCommandHandler : IRequestHandler<CreateDriverCommand, Guid>
{
    private readonly IDriverRepository _repository;
    public CreateDriverCommandHandler(IDriverRepository repository) => _repository = repository;

    public async Task<Guid> Handle(CreateDriverCommand request, CancellationToken cancellationToken)
    {
        var driver = new Driver(request.Name, request.LicenseNumber, request.Phone);
        await _repository.AddAsync(driver, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
        return driver.Id;
    }
}