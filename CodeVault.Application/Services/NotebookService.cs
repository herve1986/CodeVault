using CodeVault.Application.Dtos.NotebookDtos;
using CodeVault.Application.Notebooks;
using CodeVault.Application.Services.Interfaces;
using CodeVault.Domain;

namespace CodeVault.Application.Services;

public class NotebookService(INotebookRepository notebookRepository): INotebookService
{
    public async Task<IReadOnlyList<NotebookDto>> GetAllNotebooksAsync(
        CancellationToken cancellationToken)
    {
        var notebooks = await notebookRepository.GetAllAsync(cancellationToken);

        return notebooks.Select(n => new NotebookDto
        {
            Id = n.Id,
            Name = n.Name
        }).ToList();
    }

    public async Task<NotebookGetByIdDto> GetNotebookByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var notebook = await notebookRepository.GetByIdAsync(id, cancellationToken);

        if (notebook is null)
        {
            throw new Exception($"Notebook with ID {id} not found.");
        }

        return new NotebookGetByIdDto
        {
            Id = notebook.Id,
            NoteDto = notebook.Notes.Select(n => new NotebookNoteDto
            {
                Id = n.Id,
                Title = n.Title,
                Definition = n.Definition
            }).ToList()
        };
    }

    async Task<NotebookDto> INotebookService.CreateNotebookAsync(CreateNotebookDto notebookDto, CancellationToken cancellationToken)
    {
        var notebook = new Notebook
        {
            Id = Guid.NewGuid(),
            Name = notebookDto.Name,
        };

        var created = await notebookRepository.CreateAsync(notebook, cancellationToken);

        return new NotebookDto
        {
            Name = created.Name
        };
    }

    async Task INotebookService.DeleteNotebookAsync(Guid id, CancellationToken cancellationToken)
    {
        await notebookRepository.DeleteAsync(id, cancellationToken);
    }

    async Task<NotebookDto> INotebookService.UpdateNotebookAsync(Guid id, UpdateNotebookDto notebookDto, CancellationToken cancellationToken)
    {
        var existingNotebook = await notebookRepository.GetByIdAsync(id, cancellationToken);
        if (existingNotebook is null)
        {
            throw new Exception($"Notebook with ID {id} not found.");
        }

        var notebook = new Notebook
        {
            Id = id,
            Name = notebookDto.Name
        };

        var updated = await notebookRepository.UpdateAsync(notebook, cancellationToken);

        return new NotebookDto
        {
            Id = updated.Id,
            Name = updated.Name
        };
    }
}