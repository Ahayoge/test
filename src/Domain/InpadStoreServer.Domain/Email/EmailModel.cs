namespace InpadStoreServer.Domain.Email;

public record EmailModel(string Subject, string Body, string DestinationEmail);