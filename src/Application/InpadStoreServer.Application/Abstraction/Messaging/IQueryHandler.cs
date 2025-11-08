using InpadStoreServer.Domain.Common.Result;
using MediatR;

namespace InpadStoreServer.Application.Abstraction.Messaging;

public interface IQueryHandler<TQuery, TResponse> 
    : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>
{
}