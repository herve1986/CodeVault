using CodeVault.Domain;

namespace CodeVault.Application.Notebooks;

public interface INotebookRepository
{
    Task<IReadOnlyList<Notebook>> GetAllAsync(CancellationToken cancellationToken);
    Task<Notebook> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<Notebook> CreateAsync(Notebook notebook, CancellationToken cancellationToken);

    Task<Notebook> UpdateAsync(Notebook notebook, CancellationToken cancellationToken);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken);

}
