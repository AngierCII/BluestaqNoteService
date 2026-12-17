using FluentValidation;
using NoteService.Api.ApiModels;
using NoteService.Api.Data;

namespace NoteService.Api.Validation;

public sealed class NoteRequestValidator : AbstractValidator<NoteRequest>
{
    public NoteRequestValidator(INoteRepository repository)
    {
        RuleFor(request => request.Title)
            .Cascade(CascadeMode.Stop)
            .Must(title => !string.IsNullOrWhiteSpace(title))
            .WithMessage("A title is required.")
            .MaximumLength(200);
        RuleFor(request => request.Content)
            .Cascade(CascadeMode.Stop)
            .Must(content => !string.IsNullOrWhiteSpace(content))
            .WithMessage("Content is required.")
            .MaximumLength(10000);
        RuleFor(request => request.NoteTypeCode)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(50)
            .MustAsync(async (code, cancellationToken) =>
                await repository.GetNoteTypeAsync(code, cancellationToken) is not null)
            .WithMessage("The note type code is not valid.");
        RuleFor(request => request.NoteGroupCode)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(50)
            .MustAsync(async (code, cancellationToken) =>
                await repository.GetNoteGroupAsync(code, cancellationToken) is not null)
            .WithMessage("The note group code is not valid.");
    }
}

public sealed class NotePatchRequestValidator : AbstractValidator<NotePatchRequest>
{
    public NotePatchRequestValidator(INoteRepository repository)
    {
        RuleFor(request => request)
            .Must(request => request.Title is not null || request.Content is not null ||
                request.NoteTypeCode is not null || request.NoteGroupCode is not null)
            .WithMessage("At least one note field must be provided.");
        RuleFor(request => request.Title)
            .Must(title => title is null || (!string.IsNullOrWhiteSpace(title) && title.Length <= 200))
            .WithMessage("Title must be non-empty and no longer than 200 characters when provided.");
        RuleFor(request => request.Content)
            .Must(content => content is null || (!string.IsNullOrWhiteSpace(content) && content.Length <= 10000))
            .WithMessage("Content must be non-empty and no longer than 10000 characters when provided.");
        RuleFor(request => request.NoteTypeCode)
            .MustAsync(async (code, cancellationToken) => code is null ||
                await repository.GetNoteTypeAsync(code, cancellationToken) is not null)
            .WithMessage("The note type code is not valid.");
        RuleFor(request => request.NoteGroupCode)
            .MustAsync(async (code, cancellationToken) => code is null ||
                await repository.GetNoteGroupAsync(code, cancellationToken) is not null)
            .WithMessage("The note group code is not valid.");
    }
}
