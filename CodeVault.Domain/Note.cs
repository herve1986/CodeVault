

namespace CodeVault.Domain;

public class Note
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Title { get; set; } 
    public string? Example { get; set; } 
    public string? Definition { get; set; } 
    public Guid NotebookId { get; set; }
    public Notebook Notebook { get; set; } = default!;
}
