using CodeVault.Application.Dtos.NoteDtos;

namespace CodeVault.Application.Services.Interfaces;

public interface INoteService
{
    Task<NoteByIdDto> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<NoteDto> CreateAsync(CreateNoteDto noteDto, CancellationToken cancellationToken);
    Task<updateNoteDto> UpdateAsync(Guid id, updateNoteDto upadteNoteDto, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
