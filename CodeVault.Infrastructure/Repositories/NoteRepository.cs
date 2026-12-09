using CodeVault.Application.Repositories;
using CodeVault.Domain;
using Microsoft.EntityFrameworkCore;

namespace CodeVault.Infrastructure.Repositories;

public class NoteRepository(CodeVaultContext codeVaultContext) : INoteRepository
{
    async Task<Note> INoteRepository.CreateAsync(Note note, CancellationToken cancellationToken)
    {
        codeVaultContext.Set<Note>().Add(note);
        await codeVaultContext.SaveChangesAsync(cancellationToken);
        return note;
    }

    async Task INoteRepository.DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await codeVaultContext.Set<Note>()
            .Where(n => n.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
    }

    async Task<Note> INoteRepository.GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await codeVaultContext.Set<Note>()
           .AsNoTracking()
           .Where(n => n.Id == id)
           .OrderBy(n => n.Title)
           .FirstAsync(cancellationToken);
    }

    async Task<Note> INoteRepository.UpdateAsync(Note note, CancellationToken cancellationToken)
    {
        codeVaultContext.Set<Note>().Update(note);
        await codeVaultContext.SaveChangesAsync(cancellationToken);
        return note;
    }
}   
    


