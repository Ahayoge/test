using InpadStoreServer.Domain.Common.Result;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.Domain;

public static class RolesErrors
{
    public static Error AlreadyExist(string roleName) =>
        Error.Validation("Roles.AlreadyExist", $"The role with name = '{roleName}' already exist");
    
    public static Error CreateError(List<IdentityError> errors) =>
        Error.Validation("CreateError", string.Join('\n', errors));
}