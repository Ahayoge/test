using InpadStoreServer.Domain.Common;
using InpadStoreServer.Domain.Enums;

namespace InpadStoreServer.Domain;

/// <summary>
/// СП Таблица 7.13
/// </summary>
public class MaxMismatchFactorGroup : BaseEntity
{
    public required string Name { get; set; }
    public ConsumerGroup ConsumerGroup { get; set; }
}