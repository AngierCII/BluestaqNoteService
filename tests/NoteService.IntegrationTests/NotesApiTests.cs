using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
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
        using var factory = CreateFactory("Development", databasePath);
        using var client = factory.CreateClient();

        var seeded = await client.GetFromJsonAsync<List<NoteResponse>>("/api/v1/notes");
        Assert.NotNull(seeded);
        Assert.True(seeded.Count >= 5);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/v1/note-types")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/v1/note-groups")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/live")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/ready")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/notes")).StatusCode);

        var openApi = await client.GetStringAsync("/openapi/v1.json");
        Assert.Contains("/api/v1/notes", openApi);
        Assert.Contains("\"GENERAL\"", openApi);
        Assert.Contains("\"PERSONAL\"", openApi);
        Assert.Contains("\"examples\"", openApi);
        Assert.Contains("Meeting notes", openApi);
        Assert.DoesNotContain("noteTypeId", openApi);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/scalar/v1")).StatusCode);

        var request = new NoteRequest("Integration title", "Integration content", "GENERAL", "PERSONAL");
        var createResponse = await client.PostAsJsonAsync("/api/v1/notes", request);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<NoteResponse>();
        Assert.NotNull(created);
        Assert.Equal("GENERAL", created.NoteTypeCode);

        var invalidResponse = await client.PostAsJsonAsync("/api/v1/notes", request with { NoteTypeCode = "INVALID" });
        Assert.Equal(HttpStatusCode.BadRequest, invalidResponse.StatusCode);
        Assert.Equal("application/problem+json", invalidResponse.Content.Headers.ContentType?.MediaType);
        var invalidProblem = await invalidResponse.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(invalidProblem);
        Assert.Contains("The note type code is not valid.", invalidProblem.Errors[nameof(NoteRequest.NoteTypeCode)]);

        var missingTitleResponse = await client.PostAsJsonAsync("/api/v1/notes", request with { Title = " " });
        Assert.Equal(HttpStatusCode.BadRequest, missingTitleResponse.StatusCode);
        var emptyPatchResponse = await client.PatchAsJsonAsync($"/api/v1/notes/{created.Id}", new NotePatchRequest(null, null, null, null));
        Assert.Equal(HttpStatusCode.BadRequest, emptyPatchResponse.StatusCode);

        var replaceResponse = await client.PutAsJsonAsync($"/api/v1/notes/{created.Id}", request with { Title = "Replaced" });
        Assert.Equal(HttpStatusCode.OK, replaceResponse.StatusCode);
        var patchResponse = await client.PatchAsJsonAsync($"/api/v1/notes/{created.Id}", new NotePatchRequest("Patched", null, null, null));
        Assert.Equal(HttpStatusCode.OK, patchResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"/api/v1/notes/{created.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/api/v1/notes/{created.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/v1/notes/{created.Id}")).StatusCode);
    }

    [Fact]
    public async Task OpenApiAndScalarAreDisabledOutsideDevelopment()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"notes-{Guid.NewGuid():N}.db");
        using var factory = CreateFactory("Production", databasePath);
        using var client = factory.CreateClient();

        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/openapi/v1.json")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/scalar/v1")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/")).StatusCode);
    }

    private static WebApplicationFactory<Program> CreateFactory(string environment, string databasePath) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment(environment);
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                new Dictionary<string, string?> { ["ConnectionStrings:Notes"] = $"Data Source={databasePath}" }));
        });
}
