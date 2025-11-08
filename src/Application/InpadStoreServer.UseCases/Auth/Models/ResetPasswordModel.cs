namespace InpadStoreServer.UseCases.Auth.Models;

public record ResetPasswordModel(string Email, string Token, string Password);