namespace InpadStoreServer.Domain.Common.Result;

public class Result : IResult
{
    private readonly List<Error> _errors = [];
    private static readonly Result SuccessObject = new();
    
    public bool IsSuccess => _errors.Count < 1;
    
    public bool IsFailure => IsSuccess is false;
    
    public IReadOnlyList<Error> Errors => _errors;

    protected void AddError(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        _errors.Add(error);
    }
    
    public static Result Success() => SuccessObject;

    public static Result Error(Error error)
    {
        var result = new Result();
        result.AddError(error);
        return result;
    }

    public static Result Failure(Error error) => Error(error);
    
    public static implicit operator Result(Error error) => Error(error);
}