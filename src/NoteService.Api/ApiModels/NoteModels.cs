namespace NoteService.Api.ApiModels;

public sealed record NoteRequest(
    string Title,
    string Content,
    string NoteTypeCode,
    string NoteGroupCode);

public sealed record NotePatchRequest(
    string? Title,
    string? Content,
    string? NoteTypeCode,
    string? NoteGroupCode);

public sealed record NoteResponse(
    Guid Id,
    string Title,
    string Content,
    string NoteTypeCode,
    string NoteGroupCode,
    DateTimeOffset CreatedAtUtc,
    string CreatedBy,
    DateTimeOffset? UpdatedAtUtc,
    string? UpdatedBy);

public sealed record LookupResponse(string Code, string Name, string Description);
