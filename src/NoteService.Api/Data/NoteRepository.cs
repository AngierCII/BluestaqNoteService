using Microsoft.EntityFrameworkCore;
using NoteService.Api.DataModels;

namespace NoteService.Api.Data;

public sealed class NoteRepository(NoteDbContext db) : INoteRepository
{
    public async Task<IReadOnlyList<Note>> GetAllAsync(CancellationToken cancellationToken)
    {
        var notes = await db.Notes.AsNoTracking().Include(x => x.NoteType).Include(x => x.NoteGroup).ToListAsync(cancellationToken);
        return notes.OrderByDescending(x => x.CreatedAtUtc).ToArray();
    }

    public Task<Note?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        db.Notes.Include(x => x.NoteType).Include(x => x.NoteGroup).SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<NoteType?> GetNoteTypeAsync(string code, CancellationToken cancellationToken) =>
        db.NoteTypes.SingleOrDefaultAsync(x => x.Code == code, cancellationToken);

    public Task<NoteGroup?> GetNoteGroupAsync(string code, CancellationToken cancellationToken) =>
        db.NoteGroups.SingleOrDefaultAsync(x => x.Code == code, cancellationToken);

    public async Task<IReadOnlyList<NoteType>> GetNoteTypesAsync(CancellationToken cancellationToken) =>
        await db.NoteTypes.AsNoTracking().OrderBy(x => x.Id).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<NoteGroup>> GetNoteGroupsAsync(CancellationToken cancellationToken) =>
        await db.NoteGroups.AsNoTracking().OrderBy(x => x.Id).ToListAsync(cancellationToken);

    public void Add(Note note) => db.Notes.Add(note);
    public void Remove(Note note) => db.Notes.Remove(note);
    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}
