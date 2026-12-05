using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SCMS.Api.Data;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public class AuditService : IAuditService
{
    private readonly AppDbContext _db;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditService(AppDbContext db, IHttpContextAccessor httpContextAccessor)
    {
        _db = db;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task LogAsync(
        Guid? userId,
        string? username,
        string action,
        string entityType,
        string? entityId,
        bool success = true,
        object? metadata = null,
        CancellationToken cancellationToken = default)
    {
        var http = _httpContextAccessor.HttpContext;
        var requestId = http?.TraceIdentifier;
        var ip = http?.Connection.RemoteIpAddress?.ToString();

        string? metadataJson = null;
        if (metadata is not null)
        {
            try
            {
                metadataJson = JsonSerializer.Serialize(metadata, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });
            }
            catch
            {
                metadataJson = null;
            }
        }

        var entry = new AuditLog
        {
            UserId = userId,
            Username = username,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            Timestamp = DateTime.UtcNow,
            Success = success,
            RequestId = requestId,
            IpAddress = ip,
            Metadata = metadataJson
        };

        _db.AuditLogs.Add(entry);
        await _db.SaveChangesAsync(cancellationToken);
    }
}