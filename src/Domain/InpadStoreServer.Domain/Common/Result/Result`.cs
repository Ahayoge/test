namespace InpadStoreServer.Domain.Common.Result;

public class Result<TValue> : Result, IResult<TValue>
{
    public TValue Value { get; }

    private Result(TValue value)
    {
        Value = value;
    }

    private Result(Error error)
    {
        AddError(error);
    }
    
    public static Result<TValue> Success(TValue value) => new(value);

    public new static Result<TValue> Failure(Error error) => new(error);
    
    public static implicit operator Result<TValue>(TValue value) => new(value);

    public static implicit operator TValue(Result<TValue> result)
    {
        if (result.IsFailure)
            throw new InvalidOperationException($"Cannot convert to {typeof(TValue).Name}. Result should be successful.");

        return result.Value;
    }
    
    public static implicit operator Result<TValue>(Error error) => new(error);
}