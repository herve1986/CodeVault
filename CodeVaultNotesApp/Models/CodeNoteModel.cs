using System;

namespace BlazorApp.Models;

public class CodeNoteModel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Language { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Example { get; set; } = string.Empty;
    public string Definition { get; set; } = string.Empty;
    public bool IsFavorite { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
