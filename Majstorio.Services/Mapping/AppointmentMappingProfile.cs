using Majstorio.Model.Responses.Appointment;
using Majstorio.Services.Database;
using Mapster;

namespace Majstorio.Services.Mapping;

public class AppointmentMappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Appointment, AppointmentResponse>();
    }
}
