using FleetTracker.Application.DTOs;
using FleetTracker.Application.Exceptions;
using FleetTracker.Application.Interfaces;
using MediatR;

namespace FleetTracker.Application.Features.Auth;

public record LoginCommand : IRequest<AuthResultDto>
{
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResultDto>
{
    private readonly IUserRepository _repo;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly IPasswordHasher _passwordHasher; 

    public LoginCommandHandler(IUserRepository repo, IJwtTokenGenerator tokenGenerator, IPasswordHasher PasswordHasher)
    {
        _repo = repo;
        _tokenGenerator = tokenGenerator;
        _passwordHasher = PasswordHasher;
    }

    public async Task<AuthResultDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _repo.GetByUsernameAsync(request.Username, cancellationToken)
            ?? throw new NotFoundException("User", request.Username);
        
        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid credentials.");
        
        var token = _tokenGenerator.GenerateToken(user);

        return new AuthResultDto(user.Username, user.Role.ToString(), token);
    }
}