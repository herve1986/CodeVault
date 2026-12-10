

namespace CodeVault.Application.Dtos.NoteDtos;

public record UpdateNoteDto
{
    public required string Title { get; set; }
    public string? Example { get; set; }
    public string? Definition { get; set; }
}
