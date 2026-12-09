using Akademika.Web.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Akademika.Tests;

public class SmokeTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task HomePageResponds()
    {
        var client = factory.CreateClient();
        var response = await client.GetAsync("/");
        Assert.True(response.IsSuccessStatusCode);
        Assert.Contains("Akademika", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task AuditLogEntryCanBeStored()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<AkademikaDbContext>().UseSqlite(connection).Options;
        await using var db = new AkademikaDbContext(options);
        await db.Database.EnsureCreatedAsync();

        db.AuditLog.Add(new AuditLogEntry { OccurredAtUtc = DateTime.UtcNow, Actor = "admin", Action = "unlock-semester", Reason = "tes" });
        await db.SaveChangesAsync();

        Assert.Equal(1, await db.AuditLog.CountAsync());
    }
}
