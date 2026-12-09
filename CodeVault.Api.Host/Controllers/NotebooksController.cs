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
}
