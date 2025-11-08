using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.Infrastructure.Abstraction.Email;

namespace InpadStoreServer.UseCases.Landing.Commands.Leads;

internal sealed class LeadsCommandHandler(IEmailManager emailManager) : ICommandHandler<LeadsCommand>
{
    public async Task<Result> Handle(LeadsCommand request, CancellationToken cancellationToken)
    {
        await emailManager.QueueLeadsMessage(request.Model);
        return Result.Success();
    }
}