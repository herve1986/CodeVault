
namespace CodeVault.Domain;

public class Notebook
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public ICollection<Note> Notes { get; set; } = new HashSet<Note>();
}
