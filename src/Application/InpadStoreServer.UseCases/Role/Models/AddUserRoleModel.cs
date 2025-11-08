namespace InpadStoreServer.UseCases.Role.Models;

public class UserRoleModel
{
    public required string Email { get; init; }
    public Domain.Enums.Role Role { get; init; }
}