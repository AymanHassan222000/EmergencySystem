using EmergencySystem.Application.DTOs;
using EmergencySystem.Application.Features.User.Commands.CreateResponder;
using EmergencySystem.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmergencySystem.API.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<Response<bool>> CreateResponder(CreateResponderCommand command) 
    {
        var response = await _mediator.Send(command);

        return response;
    }



}
