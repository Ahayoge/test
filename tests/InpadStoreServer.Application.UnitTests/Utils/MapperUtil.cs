using AutoMapper;

namespace InpadStoreServer.Application.UnitTests.Utils;

public class MapperUtil
{
    public static Mapper GetTypedMapper<T>() where T : Profile
    {
        var configuration = new MapperConfiguration(cfg 
            => cfg.AddMaps(typeof(T)));

        return new Mapper(configuration);
    }

    public static Mapper GetTypedMapper(params Type[] profileTypes)
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddMaps(profileTypes));
        return new Mapper(configuration);
    }
}