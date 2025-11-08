namespace InpadStoreServer.Common.Responses;

public record ErrorResponse(string Code, string Message, IEnumerable<ErrorResponseFieldInfo> FieldErrors);