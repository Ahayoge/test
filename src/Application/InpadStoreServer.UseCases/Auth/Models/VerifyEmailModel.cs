namespace InpadStoreServer.UseCases.Auth.Models;

public class VerifyEmailModel
{
    public required string Email { get; set; }
    public required string Token { get; set; }
}