using NoteService.Api.ApiModels;
using NoteService.Api.DataModels;

namespace NoteService.Api.Mapping;

public static class NoteMapper
{
    public static NoteResponse ToResponse(this Note note) => new(
        note.Id,
        note.Title,
        note.Content,
        note.NoteType.Code,
        note.NoteGroup.Code,
        note.CreatedAtUtc,
        note.CreatedBy,
        note.UpdatedAtUtc,
        note.UpdatedBy);

    public static void Apply(this NoteRequest request, Note note, NoteType type, NoteGroup group)
    {
        note.Title = request.Title;
        note.Content = request.Content;
        note.NoteTypeId = type.Id;
        note.NoteType = type;
        note.NoteGroupId = group.Id;
        note.NoteGroup = group;
    }
}
