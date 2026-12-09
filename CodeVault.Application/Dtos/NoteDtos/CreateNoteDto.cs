
namespace CodeVault.Application.Dtos.NoteDtos;

public record CreateNoteDto
{
    public required string Title { get; set; }
    public string? Example { get; set; }
    public string? Definition { get; set; }
    public Guid NotebookId { get; set; }
}
