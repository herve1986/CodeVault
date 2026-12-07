

namespace CodeVault.Models;

public class Notebook
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public ICollection<Note> Note { get; set; } = new HashSet<Note>();
}
