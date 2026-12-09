using Microsoft.EntityFrameworkCore;

namespace Akademika.Web.Data;

/// <summary>Append-only record of sensitive actions (unlocks, grade corrections, publishing).</summary>
public class AuditLogEntry
{
    public long Id { get; set; }
    public DateTime OccurredAtUtc { get; set; }
    public string Actor { get; set; } = "";
    public string Action { get; set; } = "";
    public string? Reason { get; set; }
}

public class AkademikaDbContext(DbContextOptions<AkademikaDbContext> options) : DbContext(options)
{
    public DbSet<AuditLogEntry> AuditLog => Set<AuditLogEntry>();
}
