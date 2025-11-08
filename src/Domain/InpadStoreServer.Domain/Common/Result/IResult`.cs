namespace InpadStoreServer.Domain.Common.Result;

public interface IResult<out T> : IResult
{
    T Value { get; }
}