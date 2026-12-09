using CodeVault.Domain;

namespace CodeVault.Application.Repositories;

public interface INoteRepository
{
    Task<Note> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<Note> CreateAsync(Note note, CancellationToken cancellationToken);

    Task<Note> UpdateAsync(Note note, CancellationToken cancellationToken);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
