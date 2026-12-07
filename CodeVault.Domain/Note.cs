

namespace CodeVault.Domain;

public class Note
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Example { get; set; } = string.Empty;
    public string Definition { get; set; } = string.Empty;
    public Guid NotebookId { get; set; }
    public Notebook Notebook { get; set; } = default!;
}
