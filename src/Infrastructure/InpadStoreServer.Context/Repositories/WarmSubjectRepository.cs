using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Repositories;
using Microsoft.EntityFrameworkCore;

namespace InpadStoreServer.Context.Repositories;

public class WarmSubjectRepository(AppDbContext context) : BaseRepository<WarmSubject>(context), IWarmSubjectRepository
{
    private readonly AppDbContext _context = context;

    public override Task<WarmSubject?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _context.WarmSubjects.FirstOrDefaultAsync(x => x.Uid == id, cancellationToken);
    }
}