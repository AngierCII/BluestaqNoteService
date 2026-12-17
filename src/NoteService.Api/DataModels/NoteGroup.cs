namespace NoteService.Api.DataModels;

public sealed class NoteGroup : AuditEntity
{
    public short Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ICollection<Note> Notes { get; set; } = new List<Note>();
}
