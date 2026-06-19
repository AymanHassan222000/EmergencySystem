using EmergencySystem.Application.Features.User.Commands.CreateResponder;
using EmergencySystem.Domain.Entities;
using EmergencySystem.Domain.Enums;
using Mapster;

namespace EmergencySystem.Application.Mapping;

public sealed class UserMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CreateResponderCommand, User>()
              .Map(dest => dest.Responder, src => new Responder
              {
                  BadgeNumber = src.BadgeNumber,
                  Status = src.Status,
                  CurrentLatitude = null,
                  CurrentLongitude = null,
              })
              .Map(dest => dest.Role, _=> UserRole.Responder);


    }
}
