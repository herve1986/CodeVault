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
}