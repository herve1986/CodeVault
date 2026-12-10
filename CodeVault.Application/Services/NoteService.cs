using CodeVault.Application.Dtos.NoteDtos;
using CodeVault.Application.Repositories;
using CodeVault.Application.Services.Interfaces;
using CodeVault.Domain;

namespace CodeVault.Application.Services;

public class NoteService(INoteRepository noteRepository) : INoteService
{
    async Task<NoteDto> INoteService.CreateAsync(CreateNoteDto noteDto, CancellationToken cancellationToken)
    {
        var note = new Note
        {
            Title = noteDto.Title,
            Definition = noteDto.Definition,
            Example = noteDto.Example,
            NotebookId = noteDto.NotebookId
        };

        var created = await noteRepository.CreateAsync(note, cancellationToken);

        return new NoteDto
        {
            Id = Guid.NewGuid(),
            Title = created.Title,
            Definition = created.Definition,
            Example = created.Example,
            NotebookId = created.NotebookId
        };
    }

    async Task INoteService.DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await noteRepository.DeleteAsync(id, cancellationToken);
    }

    async Task<NoteByIdDto> INoteService.GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var note = await noteRepository.GetByIdAsync(id, cancellationToken);

        return new NoteByIdDto
        {
            Title = note.Title,
            Definition = note.Definition,
            Example = note.Example,
            NotebookId = note.NotebookId,
        };
    }

    async Task<UpdateNoteDto> INoteService.UpdateAsync(Guid id, UpdateNoteDto noteDto, CancellationToken cancellationToken)
    {
        var existingNote = await noteRepository.GetByIdAsync(id, cancellationToken);
        if (existingNote is null)
        {
            throw new Exception($"Note with ID {id} not found.");
        }

        var note = new Note
        {
            Id = existingNote.Id,
            NotebookId = existingNote.NotebookId,
            Title = noteDto.Title,
            Definition = noteDto.Definition,
            Example = noteDto.Example,
        };

        var updated = await noteRepository.UpdateAsync(note, cancellationToken);

        return new UpdateNoteDto
        {
            Title = updated.Title,
            Definition = updated.Definition,
            Example = updated.Example,
        };
    }
}
