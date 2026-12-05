using SCMS.Api.Models;

namespace SCMS.Api.Services;

public interface IAuditService
{
    Task LogAsync(
        Guid? userId,
        string? username,
        string action,
        string entityType,
        string? entityId,
        bool success = true,
        object? metadata = null,
        CancellationToken cancellationToken = default);
}