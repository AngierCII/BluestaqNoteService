using Microsoft.AspNetCore.Mvc;
using NoteService.Api.ApiModels;
using NoteService.Api.Services;

namespace NoteService.Api.Controllers;

[ApiController]
[Route("api/notes")]
public sealed class NotesController(INoteService notes) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<NoteResponse>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await notes.GetAllAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<NoteResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var note = await notes.GetByIdAsync(id, cancellationToken);
        return note is null ? NotFound() : Ok(note);
    }

    [HttpPost]
    public async Task<ActionResult<NoteResponse>> Create(NoteRequest request, CancellationToken cancellationToken)
    {
        var note = await notes.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = note.Id }, note);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<NoteResponse>> Replace(Guid id, NoteRequest request, CancellationToken cancellationToken)
    {
        var note = await notes.ReplaceAsync(id, request, cancellationToken);
        return note is null ? NotFound() : Ok(note);
    }

    [HttpPatch("{id:guid}")]
    public async Task<ActionResult<NoteResponse>> Patch(Guid id, NotePatchRequest request, CancellationToken cancellationToken)
    {
        var note = await notes.PatchAsync(id, request, cancellationToken);
        return note is null ? NotFound() : Ok(note);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        await notes.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
