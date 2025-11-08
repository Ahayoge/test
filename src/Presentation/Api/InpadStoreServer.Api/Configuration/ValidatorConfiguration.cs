using FluentValidation.AspNetCore;
using InpadStoreServer.Common.Helpers;
using InpadStoreServer.Common.Validator;

namespace InpadStoreServer.Api.Configuration;

/// <summary>
/// Extensions
/// </summary>
public static class ValidatorConfiguration
{
    /// <summary>
    /// Registering Fluent Validation
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddAppValidator(this IServiceCollection services)
    {
        services.AddFluentValidationAutoValidation(opt => { opt.DisableDataAnnotationsValidation = true; });

        ValidatorsRegisterHelper.Register(services);

        services.AddSingleton(typeof(IModelValidator<>), typeof(ModelValidator<>));

        return services;
    }
}