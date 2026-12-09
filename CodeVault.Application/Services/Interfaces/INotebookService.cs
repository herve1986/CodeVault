
using CodeVault.Application.Dtos.NotebookDtos;

namespace CodeVault.Application.Services.Interfaces;

public interface INotebookService
{
    Task<IReadOnlyList<NotebookDto>> GetAllNotebooksAsync(CancellationToken cancellation);
    Task<NotebookGetByIdDto> GetNotebookByIdAsync(Guid id, CancellationToken cancellation);
    Task<NotebookDto> CreateNotebookAsync(CreateNotebookDto notebookDto, CancellationToken cancellation);
    Task<NotebookDto> UpdateNotebookAsync(Guid id, UpdateNotebookDto notebookDto, CancellationToken cancellation);
    Task DeleteNotebookAsync(Guid id, CancellationToken cancellation);

}
