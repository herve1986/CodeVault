using CodeVault.Application.Notebooks;
using CodeVault.Domain;
using Microsoft.EntityFrameworkCore;

namespace CodeVault.Infrastructure.Repositories;

public class NotebookRepository(CodeVaultContext codeVaultContext) : INotebookRepository
{
    public async Task<IReadOnlyList<Notebook>> GetAllAsync(CancellationToken cancellationToken) =>
      await codeVaultContext.Set<Notebook>()
          .AsNoTracking()
          .OrderBy(n => n.Name)
          .ToListAsync(cancellationToken);

    public async Task<Notebook> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
      
        await codeVaultContext.Set<Notebook>()
        .AsNoTracking()
        .Include(n => n.Notes)
        .FirstAsync(n => n.Id == id, cancellationToken);
}
