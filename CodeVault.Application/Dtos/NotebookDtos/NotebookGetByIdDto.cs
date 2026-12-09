

namespace CodeVault.Application.Dtos.NotebookDtos;

public record NotebookGetByIdDto
{
    public Guid Id { get; init; }
    public List<NotebookNoteDto>? NoteDto { get; init; } = [];
}

public record NotebookNoteDto
{
    public Guid Id { get; init; }
    public required string Title { get; init; }
    public required string Definition { get; init; }
}
