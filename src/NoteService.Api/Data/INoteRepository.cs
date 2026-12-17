using NoteService.Api.DataModels;

namespace NoteService.Api.Data;

public interface INoteRepository
{
    Task<IReadOnlyList<Note>> GetAllAsync(CancellationToken cancellationToken);
    Task<Note?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<NoteType?> GetNoteTypeAsync(string code, CancellationToken cancellationToken);
    Task<NoteGroup?> GetNoteGroupAsync(string code, CancellationToken cancellationToken);
    Task<IReadOnlyList<NoteType>> GetNoteTypesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<NoteGroup>> GetNoteGroupsAsync(CancellationToken cancellationToken);
    void Add(Note note);
    void Remove(Note note);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
