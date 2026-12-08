

namespace CodeVault.Application.Dtos.NotebookDtos;

public record NotebookDto
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
}
