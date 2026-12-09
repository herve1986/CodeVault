using CodeVault.Domain;

namespace CodeVault.Application.Notebooks;

public interface INotebookRepository
{
    Task<IReadOnlyList<Notebook>> GetAllAsync(CancellationToken cancellationToken);
    Task<Notebook> GetByIdAsync(Guid id, CancellationToken cancellationToken);

}
