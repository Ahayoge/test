using AutoMapper;
using InpadStoreServer.Domain;

namespace InpadStoreServer.Application.Shared;

public class UserAccountModel
{
    public Guid Id { get; set; }
    public required string? Name { get; set; }
    public required string? Surname { get; set; }
    public required string Email { get; set; }
    public LicenseInfoModel? LicenseInfo { get; set; } 
}

public class UserAccountModelProfile : Profile
{
    public UserAccountModelProfile()
    {
        CreateMap<User, UserAccountModel>()
            .ForMember(dest => dest.LicenseInfo, opt => opt.MapFrom(x => x.License));
    }
}