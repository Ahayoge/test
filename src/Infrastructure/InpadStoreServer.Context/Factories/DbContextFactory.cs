using Microsoft.EntityFrameworkCore;

namespace InpadStoreServer.Context.Factories;

public class DbContextFactory(DbContextOptions<AppDbContext> options)
{
    public AppDbContext Create() => new (options);
}