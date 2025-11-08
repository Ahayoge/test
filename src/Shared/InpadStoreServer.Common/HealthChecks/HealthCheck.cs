namespace InpadStoreServer.Common.HealthChecks;

public record HealthCheck(string OverallStatus, IEnumerable<HealthCheckItem> HealthChecks, string TotalDuration);

public record HealthCheckItem(string Status, string Component, string Description, string Duration);