using AutoMapper;
using InpadStoreServer.Domain;

namespace InpadStoreServer.UseCases.Account.Models;

public class UpdateUserAccountInfoModel
{
    public required string Email { get; set; }
    public required string Name { get; set; }
    public string? Surname { get; set; }
}

public class UpdateUserAccountInfoModelProfile : Profile
{
    public UpdateUserAccountInfoModelProfile()
    {
        CreateMap<UpdateUserAccountInfoModel, User>();
    }
}