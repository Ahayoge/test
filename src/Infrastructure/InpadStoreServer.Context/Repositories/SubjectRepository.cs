using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Repositories;
using Microsoft.EntityFrameworkCore;

namespace InpadStoreServer.Context.Repositories;

public class SubjectRepository(AppDbContext context) : BaseRepository<Subject>(context), ISubjectRepository
{
    private readonly AppDbContext _context = context;

    public override async Task<Subject?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Subjects
            .Include(x => x.Sections)
                .ThenInclude(x => x.Consumers)
            .FirstOrDefaultAsync(x => x.Uid == id, cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}