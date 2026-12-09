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

    async Task<Notebook> INotebookRepository.CreateAsync(Notebook notebook, CancellationToken cancellationToken)
    {
        codeVaultContext.Set<Notebook>().Add(notebook);
        await codeVaultContext.SaveChangesAsync(cancellationToken);
        return notebook;
    }

    async Task INotebookRepository.DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await codeVaultContext.Set<Notebook>()
            .Where(n => n.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
    }

    async Task<Notebook> INotebookRepository.UpdateAsync(Notebook notebook, CancellationToken cancellationToken)
    {
        codeVaultContext.Set<Notebook>().Update(notebook);
        await codeVaultContext.SaveChangesAsync(cancellationToken);
        return notebook;
    }
}
