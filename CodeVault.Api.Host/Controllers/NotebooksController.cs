using CodeVault.Application.Dtos.NotebookDtos;
using CodeVault.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CodeVault.Api.Host.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotebooksController(INotebookService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<NotebookDto>>> GetAll(CancellationToken cancellationToken)
    {
        var notebooks = await service.GetAllNotebooksAsync(cancellationToken);
        return Ok(notebooks);
    }


    [HttpGet("{id:guid}")]
    public async Task<ActionResult<NotebookGetByIdDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var notebook = await service.GetNotebookByIdAsync(id, cancellationToken);
        return Ok(notebook);
    }

    [HttpPost]
    public async Task<ActionResult<NotebookDto>> Create(
     [FromBody] CreateNotebookDto notebookDto, CancellationToken cancellationToken)
    {
        var createdNotebook = await service.CreateNotebookAsync(notebookDto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = createdNotebook.Id }, createdNotebook);
    }


    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await service.DeleteNotebookAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<NotebookDto>> Update(Guid id, [FromBody] UpdateNotebookDto notebookDto, CancellationToken cancellationToken)
    {
        var updatedNotebook = await service.UpdateNotebookAsync(id, notebookDto, cancellationToken);
        return Ok(updatedNotebook);
    }

}
