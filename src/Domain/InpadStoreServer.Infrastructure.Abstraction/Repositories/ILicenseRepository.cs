using System.Linq.Expressions;
using InpadStoreServer.Domain;

namespace InpadStoreServer.Infrastructure.Abstraction.Repositories;

public interface ILicenseRepository : IBaseRepository<License, Guid>
{
    Task<License?> FindBy(Expression<Func<License, bool>> predicate);
}