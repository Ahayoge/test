using InpadStoreServer.Application.Abstraction.Messaging;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.UseCases.Licenses.Models;

namespace InpadStoreServer.UseCases.Licenses.Queries.GetLicenses;

public sealed record GetLicensesQuery(LicenseQueryModel Query) : IQuery<PagedList<UserLicenseModel>>;