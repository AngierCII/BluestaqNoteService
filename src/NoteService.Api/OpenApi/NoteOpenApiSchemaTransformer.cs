using System.Text.Json.Nodes;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using NoteService.Api.ApiModels;

namespace NoteService.Api.OpenApi;

public sealed class NoteOpenApiSchemaTransformer : IOpenApiSchemaTransformer
{
    public Task TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken cancellationToken)
    {
        var propertyName = context.JsonPropertyInfo?.Name;
        if (propertyName == "noteTypeCode")
        {
            schema.Enum = [JsonValue.Create("GENERAL"), JsonValue.Create("TASK"), JsonValue.Create("IDEA")];
            schema.Description = "A valid note type code. See GET /api/v1/note-types.";
        }
        else if (propertyName == "noteGroupCode")
        {
            schema.Enum = [JsonValue.Create("PERSONAL"), JsonValue.Create("WORK"), JsonValue.Create("SHARED")];
            schema.Description = "A valid note group code. See GET /api/v1/note-groups.";
        }

        var modelType = context.JsonTypeInfo?.Type;
        if (modelType == typeof(NoteRequest))
        {
            schema.Examples = [JsonNode.Parse("""{"title":"Meeting notes","content":"Discuss project milestones.","noteTypeCode":"GENERAL","noteGroupCode":"WORK"}""")!];
        }
        else if (modelType == typeof(NotePatchRequest))
        {
            schema.Examples = [JsonNode.Parse("""{"title":"Updated meeting notes"}""")!];
        }
        else if (modelType == typeof(NoteResponse))
        {
            schema.Examples = [JsonNode.Parse("""{"id":"7f04a399-9019-4c5d-96c1-3bfc53f0f8a1","title":"Meeting notes","content":"Discuss project milestones.","noteTypeCode":"GENERAL","noteGroupCode":"WORK","createdAtUtc":"2026-01-01T12:00:00Z","createdBy":"system","updatedAtUtc":null,"updatedBy":null}""")!];
        }
        else if (modelType == typeof(LookupResponse))
        {
            schema.Examples = [JsonNode.Parse("""{"code":"GENERAL","name":"General","description":"General notes"}""")!];
        }

        return Task.CompletedTask;
    }
}
