using InpadStoreServer.Domain.Common.Result;
using MediatR;

namespace InpadStoreServer.Application.Abstraction.Messaging;

public interface ICommand : IRequest<Result>
{
}

public interface ICommand<TResponse> : IRequest<Result<TResponse>>
{
}