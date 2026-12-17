using Asp.Versioning;
// using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NoteService.Api.ApiModels;
using NoteService.Api.Services;

namespace NoteService.Api.Controllers;

[ApiController]
// [Authorize]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/notes")]
public sealed class NotesController(INoteService notes) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<NoteResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<NoteResponse>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await notes.GetAllAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(NoteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<NoteResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var note = await notes.GetByIdAsync(id, cancellationToken);
        return note is null ? NotFound() : Ok(note);
    }

    [HttpPost]
    [ProducesResponseType(typeof(NoteResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<NoteResponse>> Create(NoteRequest request, CancellationToken cancellationToken)
    {
        var note = await notes.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = note.Id }, note);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(NoteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<NoteResponse>> Replace(Guid id, NoteRequest request, CancellationToken cancellationToken)
    {
        var note = await notes.ReplaceAsync(id, request, cancellationToken);
        return note is null ? NotFound() : Ok(note);
    }

    [HttpPatch("{id:guid}")]
    [ProducesResponseType(typeof(NoteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<NoteResponse>> Patch(Guid id, NotePatchRequest request, CancellationToken cancellationToken)
    {
        var note = await notes.PatchAsync(id, request, cancellationToken);
        return note is null ? NotFound() : Ok(note);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        await notes.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
