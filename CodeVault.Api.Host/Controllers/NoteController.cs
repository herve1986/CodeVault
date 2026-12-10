using CodeVault.Application.Dtos.NoteDtos;
using CodeVault.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CodeVault.Api.Host.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NoteController(INoteService noteService): ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<NoteByIdDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var note = await noteService.GetByIdAsync(id, cancellationToken);
        return Ok(note);
    }

    [HttpPost]
    public async Task<ActionResult<NoteDto>> Create([FromBody] CreateNoteDto noteDto, CancellationToken cancellationToken)
    {
        var createdNote = await noteService.CreateAsync(noteDto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = createdNote.Id }, createdNote);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UpdateNoteDto>> Update(Guid id, [FromBody] UpdateNoteDto noteDto, CancellationToken cancellationToken)
    {
        var updatedNote = await noteService.UpdateAsync(id, noteDto, cancellationToken);
        return Ok(updatedNote);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await noteService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }


}
