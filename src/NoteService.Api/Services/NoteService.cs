using Microsoft.AspNetCore.Http;
using NoteService.Api.ApiModels;
using NoteService.Api.Data;
using NoteService.Api.DataModels;
using NoteService.Api.Mapping;

namespace NoteService.Api.Services;

public sealed class InvalidLookupCodeException(string lookup, string code)
    : Exception($"The {lookup} code '{code}' is not valid.");

public interface INoteService
{
    Task<IReadOnlyList<NoteResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<NoteResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<NoteResponse> CreateAsync(NoteRequest request, CancellationToken cancellationToken);
    Task<NoteResponse?> ReplaceAsync(Guid id, NoteRequest request, CancellationToken cancellationToken);
    Task<NoteResponse?> PatchAsync(Guid id, NotePatchRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<LookupResponse>> GetNoteTypesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<LookupResponse>> GetNoteGroupsAsync(CancellationToken cancellationToken);
}

public sealed class NotesService(INoteRepository repository, IHttpContextAccessor httpContextAccessor) : INoteService
{
    public async Task<IReadOnlyList<NoteResponse>> GetAllAsync(CancellationToken cancellationToken) =>
        (await repository.GetAllAsync(cancellationToken)).Select(x => x.ToResponse()).ToArray();

    public async Task<NoteResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        (await repository.GetByIdAsync(id, cancellationToken))?.ToResponse();

    public async Task<NoteResponse> CreateAsync(NoteRequest request, CancellationToken cancellationToken)
    {
        var (type, group) = await GetLookupsAsync(request.NoteTypeCode, request.NoteGroupCode, cancellationToken);
        var note = new Note { Id = Guid.NewGuid(), CreatedAtUtc = DateTimeOffset.UtcNow, CreatedBy = GetActor() };
        request.Apply(note, type, group);
        repository.Add(note);
        await repository.SaveChangesAsync(cancellationToken);
        return note.ToResponse();
    }

    public async Task<NoteResponse?> ReplaceAsync(Guid id, NoteRequest request, CancellationToken cancellationToken)
    {
        var note = await repository.GetByIdAsync(id, cancellationToken);
        if (note is null) return null;
        var (type, group) = await GetLookupsAsync(request.NoteTypeCode, request.NoteGroupCode, cancellationToken);
        request.Apply(note, type, group);
        SetUpdated(note);
        await repository.SaveChangesAsync(cancellationToken);
        return note.ToResponse();
    }

    public async Task<NoteResponse?> PatchAsync(Guid id, NotePatchRequest request, CancellationToken cancellationToken)
    {
        var note = await repository.GetByIdAsync(id, cancellationToken);
        if (note is null) return null;
        if (request.Title is not null) note.Title = request.Title;
        if (request.Content is not null) note.Content = request.Content;
        if (request.NoteTypeCode is not null)
        {
            note.NoteType = await repository.GetNoteTypeAsync(request.NoteTypeCode, cancellationToken)
                ?? throw new InvalidLookupCodeException("note type", request.NoteTypeCode);
            note.NoteTypeId = note.NoteType.Id;
        }
        if (request.NoteGroupCode is not null)
        {
            note.NoteGroup = await repository.GetNoteGroupAsync(request.NoteGroupCode, cancellationToken)
                ?? throw new InvalidLookupCodeException("note group", request.NoteGroupCode);
            note.NoteGroupId = note.NoteGroup.Id;
        }
        SetUpdated(note);
        await repository.SaveChangesAsync(cancellationToken);
        return note.ToResponse();
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var note = await repository.GetByIdAsync(id, cancellationToken);
        if (note is null) return false;
        repository.Remove(note);
        await repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<LookupResponse>> GetNoteTypesAsync(CancellationToken cancellationToken) =>
        (await repository.GetNoteTypesAsync(cancellationToken)).Select(x => new LookupResponse(x.Code, x.Name, x.Description)).ToArray();

    public async Task<IReadOnlyList<LookupResponse>> GetNoteGroupsAsync(CancellationToken cancellationToken) =>
        (await repository.GetNoteGroupsAsync(cancellationToken)).Select(x => new LookupResponse(x.Code, x.Name, x.Description)).ToArray();

    private async Task<(NoteType Type, NoteGroup Group)> GetLookupsAsync(string typeCode, string groupCode, CancellationToken cancellationToken)
    {
        var type = await repository.GetNoteTypeAsync(typeCode, cancellationToken)
            ?? throw new InvalidLookupCodeException("note type", typeCode);
        var group = await repository.GetNoteGroupAsync(groupCode, cancellationToken)
            ?? throw new InvalidLookupCodeException("note group", groupCode);
        return (type, group);
    }

    private string GetActor() => httpContextAccessor.HttpContext?.User.Identity?.Name ?? "system";

    private void SetUpdated(Note note)
    {
        note.UpdatedAtUtc = DateTimeOffset.UtcNow;
        note.UpdatedBy = GetActor();
    }
}
