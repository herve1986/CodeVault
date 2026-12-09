using CodeVault.Application.Dtos.NotebookDtos;
using CodeVault.Application.Notebooks;
using CodeVault.Application.Services.Interfaces;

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
            NoteDto = notebook.Notes.Select(n => new NoteDto
            {
                Id = n.Id,
                Title = n.Title,
                Definition = n.Definition
            }).ToList()
        };
    }
}