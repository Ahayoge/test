using AutoMapper;
using InpadStoreServer.Domain;

namespace InpadStoreServer.UseCases.Sections.Models;

public class UpdateSectionModel
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public double PowerLimit { get; set; }
    public double Floors { get; set; }
}

public class UpdateInputDeviceModelProfile : Profile
{
    public UpdateInputDeviceModelProfile()
    {
        CreateMap<UpdateSectionModel, Section>()
            .ForMember(x => x.Id, opt => opt.Ignore());
    }
}