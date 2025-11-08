using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Repositories;
using Microsoft.EntityFrameworkCore;

namespace InpadStoreServer.Context.Repositories;

public class SectionRepository(AppDbContext context) : BaseRepository<Section>(context), ISectionRepository
{
    private readonly AppDbContext _context = context;

    public override async Task<Section?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Sections
            .Include(x => x.Subject)
            .Include(x => x.Consumers)
            .FirstOrDefaultAsync(x => x.Uid == id, cancellationToken: cancellationToken);
    }

    public Task<bool> HasCalculating(Guid sectionId)
    {
        return _context.Sections
            .Where(x => x.Uid == sectionId)
            .AnyAsync();
    }
}