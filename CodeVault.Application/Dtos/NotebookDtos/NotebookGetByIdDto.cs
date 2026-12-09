

namespace CodeVault.Application.Dtos.NotebookDtos;

public record NotebookGetByIdDto
{
    public Guid Id { get; init; }
    public List<NoteDto>? NoteDto { get; init; } = [];
}

public record NoteDto
{
    public Guid Id { get; init; }
    public required string Title { get; init; }
    public required string Definition { get; init; }
}
