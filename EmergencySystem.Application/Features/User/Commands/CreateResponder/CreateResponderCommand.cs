using EmergencySystem.Application.DTOs;
using EmergencySystem.Domain.Enums;
using MediatR;

namespace EmergencySystem.Application.Features.User.Commands.CreateResponder;

public sealed record CreateResponderCommand(
    string UserName,
    string Email,
    string Password,
    string ConfirmPassword,
    string BadgeNumber,
    ResponderStatus Status
) :IRequest<Response<bool>>;
