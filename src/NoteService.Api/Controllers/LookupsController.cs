using Asp.Versioning;
// using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NoteService.Api.ApiModels;
using NoteService.Api.Services;

namespace NoteService.Api.Controllers;

[ApiController]
// [Authorize]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}")]
public sealed class LookupsController(INoteService notes) : ControllerBase
{
    [HttpGet("note-types")]
    [ProducesResponseType(typeof(IReadOnlyList<LookupResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LookupResponse>>> GetNoteTypes(CancellationToken cancellationToken) =>
        Ok(await notes.GetNoteTypesAsync(cancellationToken));

    [HttpGet("note-groups")]
    [ProducesResponseType(typeof(IReadOnlyList<LookupResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LookupResponse>>> GetNoteGroups(CancellationToken cancellationToken) =>
        Ok(await notes.GetNoteGroupsAsync(cancellationToken));
}
