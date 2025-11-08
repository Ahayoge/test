using InpadStoreServer.Infrastructure.Abstraction.Email;
using Microsoft.Extensions.DependencyInjection;

namespace InpadStoreServer.Services.EmailSender;

public static class DependencyInjection
{
    public static IServiceCollection AddEmailSender(this IServiceCollection services)
    {
        services.AddSingleton<IEmailSender, EmailSender>();
        services.AddTransient<IEmailMessagePreparer, EmailMessagePreparer>();
        services.AddTransient<IEmailManager, EmailManager>();

        return services;
    }
}