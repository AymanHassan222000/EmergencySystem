using EmergencySystem.Application.DTOs;
using EmergencySystem.Application.Interfaces;
using Mapster;
using MediatR;

namespace EmergencySystem.Application.Features.User.Commands.CreateResponder;

public sealed class CreateResponderCommandHandler : IRequestHandler<CreateResponderCommand, Response<bool>>
{
    private readonly IUserRepository _userRepo;
    private readonly IHashingService _hashingService;
    public CreateResponderCommandHandler(IUserRepository userRepo, IHashingService hashingService)
    {
        _userRepo = userRepo;
        _hashingService = hashingService;
    }

    public async Task<Response<bool>> Handle(CreateResponderCommand request, CancellationToken cancellationToken)
    {
        var user = request.Adapt<Domain.Entities.User>();
        user.PasswordHash = _hashingService.Hash(request.Password);

        await _userRepo.AddAsync(user);
        await _userRepo.SaveChangesAsync();

        return Response<bool>.Success(true,"Create responder is success.");
    }
}
