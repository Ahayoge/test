using System.Text.Json.Serialization;
using AutoMapper;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Enums;

namespace InpadStoreServer.Application.Shared;

public class LicenseInfoModel
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public LicenseType LicenseType { get; init; }
    
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public LicenseStatus LicenseStatus { get; init; }
    
    public DateTime ExpiredAt { get; init; }
}

public class LicenseInfoModelProfile : Profile
{
    public LicenseInfoModelProfile()
    {
        CreateMap<License, LicenseInfoModel>();
    }
}