using Microsoft.AspNetCore.Mvc;
using NoteService.Api.ApiModels;
using NoteService.Api.Services;

namespace NoteService.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class LookupsController(INoteService notes) : ControllerBase
{
    [HttpGet("note-types")]
    public async Task<ActionResult<IReadOnlyList<LookupResponse>>> GetNoteTypes(CancellationToken cancellationToken) =>
        Ok(await notes.GetNoteTypesAsync(cancellationToken));

    [HttpGet("note-groups")]
    public async Task<ActionResult<IReadOnlyList<LookupResponse>>> GetNoteGroups(CancellationToken cancellationToken) =>
        Ok(await notes.GetNoteGroupsAsync(cancellationToken));
}
