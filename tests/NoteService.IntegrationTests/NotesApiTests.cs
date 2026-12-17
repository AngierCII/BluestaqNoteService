using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using NoteService.Api.ApiModels;

namespace NoteService.IntegrationTests;

public sealed class NotesApiTests
{
    [Fact]
    public async Task NotesCrudAndLookupEndpointsWorkAgainstSqlite()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"notes-{Guid.NewGuid():N}.db");
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                new Dictionary<string, string?> { ["ConnectionStrings:Notes"] = $"Data Source={databasePath}" }));
        });
        using var client = factory.CreateClient();

        var seeded = await client.GetFromJsonAsync<List<NoteResponse>>("/api/notes");
        Assert.NotNull(seeded);
        Assert.True(seeded.Count >= 5);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/note-types")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/note-groups")).StatusCode);

        var request = new NoteRequest("Integration title", "Integration content", "GENERAL", "PERSONAL");
        var createResponse = await client.PostAsJsonAsync("/api/notes", request);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<NoteResponse>();
        Assert.NotNull(created);
        Assert.Equal("GENERAL", created.NoteTypeCode);

        var replaceResponse = await client.PutAsJsonAsync($"/api/notes/{created.Id}", request with { Title = "Replaced" });
        Assert.Equal(HttpStatusCode.OK, replaceResponse.StatusCode);
        var patchResponse = await client.PatchAsJsonAsync($"/api/notes/{created.Id}", new NotePatchRequest("Patched", null, null, null));
        Assert.Equal(HttpStatusCode.OK, patchResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"/api/notes/{created.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/api/notes/{created.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/notes/{created.Id}")).StatusCode);
    }
}
