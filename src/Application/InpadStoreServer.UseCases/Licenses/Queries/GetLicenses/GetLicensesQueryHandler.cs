using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Common.Result;
using InpadStoreServer.UseCases.Licenses.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace InpadStoreServer.UseCases.Licenses.Queries.GetLicenses;

internal sealed class GetLicensesQueryHandler(
    UserManager<User> userManager) : IQueryHandler<GetLicensesQuery, PagedList<UserLicenseModel>>
{
    public async Task<Result<PagedList<UserLicenseModel>>> Handle(GetLicensesQuery request, CancellationToken cancellationToken)
    {
        var query = request.Query;
        var userQuery = userManager.Users
            .Include(x => x.License)
            .AsQueryable();
        
        if (string.IsNullOrWhiteSpace(query.Email) is false)
        {
            userQuery = userQuery.Where(u => u.Email.ToLower().Contains(query.Email));
        }
        
        var users = await userQuery
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken: cancellationToken);

        List<UserLicenseModel> licenses = [];
        foreach (var user in users)
        {
            var model = new UserLicenseModel { Email = user.Email ?? string.Empty };
            if (user.License is not null)
            {
                model.LicenseInfo = new LicenseInfoModel
                {
                    LicenseStatus = user.License.LicenseStatus,
                    LicenseType = user.License.LicenseType,
                    ExpiredAt = user.License.ExpiredAt,
                };
            }
            model.Role = (await userManager.GetRolesAsync(user)).FirstOrDefault() ?? string.Empty;
            licenses.Add(model);
        }

        return new PagedList<UserLicenseModel>(licenses, query.Page, query.PageSize);
    }
}