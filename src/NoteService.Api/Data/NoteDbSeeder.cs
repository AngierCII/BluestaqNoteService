using Microsoft.EntityFrameworkCore;
using NoteService.Api.DataModels;

namespace NoteService.Api.Data;

public static class NoteDbSeeder
{
    public static async Task SeedAsync(NoteDbContext db, CancellationToken cancellationToken = default)
    {
        await db.Database.EnsureCreatedAsync(cancellationToken);
        if (await db.Notes.AnyAsync(cancellationToken))
        {
            return;
        }

        var types = await db.NoteTypes.ToDictionaryAsync(x => x.Code, cancellationToken);
        var groups = await db.NoteGroups.ToDictionaryAsync(x => x.Code, cancellationToken);
        var now = DateTimeOffset.UtcNow;
        var notes = new[]
        {
            ("Welcome", "Welcome to your notes service.", "GENERAL", "PERSONAL"),
            ("Plan the week", "Review priorities for the coming week.", "TASK", "PERSONAL"),
            ("API idea", "Keep note APIs small and predictable.", "IDEA", "WORK"),
            ("Meeting notes", "Capture key decisions and action items.", "GENERAL", "WORK"),
            ("Read later", "Save useful references for later.", "TASK", "SHARED")
        };

        db.Notes.AddRange(notes.Select((item, index) => new Note
        {
            Id = Guid.NewGuid(),
            Title = item.Item1,
            Content = item.Item2,
            NoteTypeId = types[item.Item3].Id,
            NoteType = types[item.Item3],
            NoteGroupId = groups[item.Item4].Id,
            NoteGroup = groups[item.Item4],
            CreatedAtUtc = now.AddTicks(index),
            CreatedBy = "seed"
        }));
        await db.SaveChangesAsync(cancellationToken);
    }
}
