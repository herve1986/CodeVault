
using CodeVault.Application.Dtos.NotebookDtos;

namespace CodeVault.Application.Services.Interfaces;

public interface INotebookService
{
    Task<IReadOnlyList<NotebookDto>> GetAllNotebooksAsync(CancellationToken cancellation);
    Task<NotebookGetByIdDto> GetNotebookByIdAsync(Guid id, CancellationToken cancellation);
}
