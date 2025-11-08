using System.Linq.Expressions;
using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Repositories;
using Microsoft.EntityFrameworkCore;

namespace InpadStoreServer.Context.Repositories;

public class LicenseRepository(AppDbContext context) : BaseRepository<License>(context), ILicenseRepository
{
    private readonly AppDbContext _context = context;

    public Task<License?> FindBy(Expression<Func<License, bool>> predicate)
    {
        return _context.Licenses.FirstOrDefaultAsync(predicate);
    }
}