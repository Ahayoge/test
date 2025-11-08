using InpadStoreServer.Domain.Common.Result;
using MediatR;

namespace InpadStoreServer.Application.Abstraction.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}