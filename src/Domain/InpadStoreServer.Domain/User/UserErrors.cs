using InpadStoreServer.Domain.Common.Result;
using Microsoft.AspNetCore.Identity;

namespace InpadStoreServer.Domain;

public class UserErrors
{
    public static Error SameUser =>
        Error.Conflict("User.SameUser", "User should have unique email");

    public static Error NotFound(Guid userId) =>
        Error.NotFound("Users.NotFound", $"User with id={userId} was not found");

    public static Error NotFoundByEmail(string email) =>
        Error.NotFound("Users.NotFoundEmail", $"User with email={email} was not found");

    public static Error CreateError(IEnumerable<IdentityError> errors) =>
        Error.Conflict("Users.CreateUser", string.Join('\n', errors));

    public static Error RefreshError() =>
        Error.Forbidden("Users.RefreshTokenExpired", "The user refresh token is expired");

    public static Error UpdateError(IEnumerable<IdentityError> errors) =>
        Error.Conflict("Users.UpdateUser", string.Join('\n', errors));

    public static Error VerifyEmail(IEnumerable<IdentityError> errors) =>
        Error.Conflict("Users.VerifyEmail", string.Join('\n', errors));

    public static Error ResetPassword(string message) =>
        Error.Conflict("Users.ResetPassword", $"Reset user password is wrong. {message}");

    public static Error InvalidPassword() =>
        Error.Validation("Users.InvalidPassword", "Invalid old password");

    public static Error NotAuthorized() =>
        Error.Validation("Users.NotAuthorized", "User is not authorized");
    
    public static Error LoginError() =>
        Error.Validation("Users.LoginError", "Invalid email or password");
    
    public static Error EmailAlreadyConfirmed() =>
        Error.Conflict("Users.EmailAlreadyConfirmed", "The user's email has already been confirmed");
    
    public static Error AddRoleError(List<IdentityError> errors) =>
        Error.Validation("Users.AddRoleError", string.Join('\n', errors));
    
    public static Error RoleAlreadyExist(string role) =>
        Error.Validation("Users.RoleAlreadyExist", $"The role {role} is already exist");
    
    public static Error RemoveRoleError(List<IdentityError> errors) =>
        Error.Validation("Users.RemoveRoleError", string.Join('\n', errors));
    
    public static Error LicenseIsInvalid() =>
        Error.Forbidden("Users.LicenseIsNotValid", "License is invalid");
}