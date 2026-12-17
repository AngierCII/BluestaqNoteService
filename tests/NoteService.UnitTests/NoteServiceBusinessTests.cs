using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NoteService.Api.ApiModels;
using NoteService.Api.Data;
using NoteService.Api.Services;

namespace NoteService.UnitTests;

public sealed class NoteServiceBusinessTests
{
    [Fact]
    public async Task CreateAndPatchPersistMappedValuesAndAuditFields()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<NoteDbContext>().UseSqlite(connection).Options;
        await using var db = new NoteDbContext(options);
        await NoteDbSeeder.SeedAsync(db);
        var service = new NotesService(new NoteRepository(db), new HttpContextAccessor());

        var created = await service.CreateAsync(
            new NoteRequest("Test title", "Test content", "GENERAL", "PERSONAL"), CancellationToken.None);
        var updated = await service.PatchAsync(
            created.Id, new NotePatchRequest("Updated title", null, null, null), CancellationToken.None);

        Assert.NotNull(updated);
        Assert.Equal("Updated title", updated.Title);
        Assert.Equal("GENERAL", updated.NoteTypeCode);
        Assert.Equal("PERSONAL", updated.NoteGroupCode);
        Assert.Equal("system", updated.CreatedBy);
        Assert.NotNull(updated.UpdatedAtUtc);
        Assert.Equal("system", updated.UpdatedBy);
    }
}
