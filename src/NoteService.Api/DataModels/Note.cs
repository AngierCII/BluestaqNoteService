namespace NoteService.Api.DataModels;

public sealed class Note : AuditEntity
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public short NoteTypeId { get; set; }
    public NoteType NoteType { get; set; } = null!;
    public short NoteGroupId { get; set; }
    public NoteGroup NoteGroup { get; set; } = null!;
}
