using System.Text.Json;
using System.Text.Json.Serialization;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.WarmAggregate;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace InpadStoreServer.Context.Seeder;

public static class DbSeeder
{
    private static IServiceScope ServiceScope(IServiceProvider serviceProvider)
    {
        return serviceProvider.GetService<IServiceScopeFactory>()!.CreateScope();
    }

    private static AppDbContext DbContext(IServiceProvider serviceProvider)
    {
        return ServiceScope(serviceProvider)
            .ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext();
    }

    public static void Execute(IServiceProvider serviceProvider)
    {
        Task.Run(async () =>
            {
                await AddRegionData(serviceProvider).ConfigureAwait(false);
                await AddWarmRegionData(serviceProvider).ConfigureAwait(false);
                await AddKnownConsumerData(serviceProvider).ConfigureAwait(false);
                await AddMaxMismatchFactorData(serviceProvider).ConfigureAwait(false);
                await AddRoles(serviceProvider).ConfigureAwait(false);
                await AddAdmin(serviceProvider).ConfigureAwait(false);
                await AddTestUser(serviceProvider).ConfigureAwait(false);
            })
            .GetAwaiter()
            .GetResult();
    }

    private static async Task AddRoles(IServiceProvider serviceProvider)
    {
        await using var context = DbContext(serviceProvider);

        if (await context.Roles.AnyAsync())
            return;

        var roleManager = ServiceScope(serviceProvider).ServiceProvider.GetRequiredService<RoleManager<UserRole>>();
        await roleManager.CreateAsync(UserRole.Admin);
        await roleManager.CreateAsync(UserRole.Manager);
        await roleManager.CreateAsync(UserRole.User);
    }

    private static async Task AddAdmin(IServiceProvider serviceProvider)
    {
        var admin = SeedData.Admin;
        var userManager = ServiceScope(serviceProvider).ServiceProvider.GetRequiredService<UserManager<User>>();
        if (admin.Email != null && await userManager.FindByEmailAsync(admin.Email) is not null)
            return;
        admin.PasswordHash = userManager.PasswordHasher.HashPassword(admin, admin.PasswordHash ?? string.Empty);
        await userManager.CreateAsync(admin);
        await userManager.AddToRoleAsync(admin, nameof(UserRole.Admin));
    }
    
    private static async Task AddTestUser(IServiceProvider serviceProvider)
    {
        var test = SeedData.Test;
        var userManager = ServiceScope(serviceProvider).ServiceProvider.GetRequiredService<UserManager<User>>();
        if (test.Email != null && await userManager.FindByEmailAsync(test.Email) is not null)
            return;
        test.PasswordHash = userManager.PasswordHasher.HashPassword(test, test.PasswordHash ?? string.Empty);
        await userManager.CreateAsync(test);
        await userManager.AddToRoleAsync(test, nameof(UserRole.Admin));
    }

    private static async Task AddKnownConsumerData(IServiceProvider serviceProvider)
    {
        await using var context = DbContext(serviceProvider);

        if (await context.KnownConsumers.AnyAsync())
            return;

        var regions = ReadFromJson<KnownConsumer>("Resources/Consumers.json");
        context.KnownConsumers.AddRange(regions);
        await context.SaveChangesAsync().ConfigureAwait(false);
    }

    private static async Task AddRegionData(IServiceProvider serviceProvider)
    {
        await using var context = DbContext(serviceProvider);

        if (await context.Regions.AnyAsync())
            return;

        var regions = ReadFromJson<Region>("Resources/Regions.json");
        regions = regions.Select(x => new Region(x.Name, x.CorrectionFactor, $"{x.Name} {x.CorrectionFactor}")).ToList();
        context.Regions.AddRange(regions);
        await context.SaveChangesAsync().ConfigureAwait(false);
    }

    private static async Task AddWarmRegionData(IServiceProvider serviceProvider)
    {
        await using var context = DbContext(serviceProvider);

        if (await context.WarmRegions.AnyAsync())
            return;
        
        var regions = ReadFromJson<WarmRegion>("Resources/WarmRegions.json");
        context.WarmRegions.AddRange(regions);
        await context.SaveChangesAsync().ConfigureAwait(false);
    }
    
    private static async Task AddMaxMismatchFactorData(IServiceProvider serviceProvider)
    {
        await using var context = DbContext(serviceProvider);

        if (await context.MaxMismatchFactorGroups.AnyAsync())
            return;
        
        var data = ReadFromJson<MaxMismatchFactorGroup>("Resources/SP7.13.json");
        context.MaxMismatchFactorGroups.AddRange(data);
        await context.SaveChangesAsync().ConfigureAwait(false);
    }

    private static IList<T> ReadFromJson<T>(string path)
    {
        using var stream = new StreamReader(path);
        var json = stream.ReadToEnd();
        var options = new JsonSerializerOptions { Converters = { new JsonStringEnumConverter() } };
        var data = JsonSerializer.Deserialize<List<T>>(json, options);
        return data ?? throw new FileNotFoundException($"No file found by path '{path}'");
    }
}