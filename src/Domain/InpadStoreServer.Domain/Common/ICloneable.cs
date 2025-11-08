namespace InpadStoreServer.Domain.Common;

public interface ICloneable<out T>
{
    T Clone();
}