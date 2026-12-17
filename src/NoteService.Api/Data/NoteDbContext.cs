using Microsoft.EntityFrameworkCore;
using NoteService.Api.DataModels;

namespace NoteService.Api.Data;

public sealed class NoteDbContext(DbContextOptions<NoteDbContext> options) : DbContext(options)
{
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<NoteType> NoteTypes => Set<NoteType>();
    public DbSet<NoteGroup> NoteGroups => Set<NoteGroup>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NoteType>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Code).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(1000).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<NoteGroup>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Code).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(1000).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<Note>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Content).HasMaxLength(10000).IsRequired();
            entity.HasOne(x => x.NoteType).WithMany(x => x.Notes).HasForeignKey(x => x.NoteTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.NoteGroup).WithMany(x => x.Notes).HasForeignKey(x => x.NoteGroupId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<NoteType>().HasData(
            new NoteType { Id = 1, Code = "GENERAL", Name = "General", Description = "General notes", CreatedAtUtc = DateTimeOffset.UnixEpoch, CreatedBy = "seed" },
            new NoteType { Id = 2, Code = "TASK", Name = "Task", Description = "Actionable tasks", CreatedAtUtc = DateTimeOffset.UnixEpoch, CreatedBy = "seed" },
            new NoteType { Id = 3, Code = "IDEA", Name = "Idea", Description = "Ideas and reminders", CreatedAtUtc = DateTimeOffset.UnixEpoch, CreatedBy = "seed" });
        modelBuilder.Entity<NoteGroup>().HasData(
            new NoteGroup { Id = 1, Code = "PERSONAL", Name = "Personal", Description = "Personal notes", CreatedAtUtc = DateTimeOffset.UnixEpoch, CreatedBy = "seed" },
            new NoteGroup { Id = 2, Code = "WORK", Name = "Work", Description = "Work notes", CreatedAtUtc = DateTimeOffset.UnixEpoch, CreatedBy = "seed" },
            new NoteGroup { Id = 3, Code = "SHARED", Name = "Shared", Description = "Notes for sharing", CreatedAtUtc = DateTimeOffset.UnixEpoch, CreatedBy = "seed" });
    }
}
