using CodeVault.Domain;
using Microsoft.EntityFrameworkCore;

namespace CodeVault.Infrastructure;

public class DbInitializer
{
    public static void Initialize(DbContext context)
    {
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        var noteBook1 = new Notebook {Id = Guid.NewGuid(), Name = "C#" };
        var noteBook2 = new Notebook {Id = Guid.NewGuid(), Name = "Python" };
        var noteBook3 = new Notebook {Id = Guid.NewGuid(), Name = "Java" };

        var note1 = new Note
        {
            Title = "C# constructeur",
            Definition = "A constructor is a special method that is called when an object of a class is created.",
            Example = "class Personne\r\n{\r\n    // Attributs\r\n    public string nom;\r\n    public int age;\r\n\r\n    // Constructeur\r\n    public Personne(string nom, int age)\r\n    {\r\n        this.nom = nom;\r\n        this.age = age;\r\n    }",
            NotebookId = noteBook1.Id
        };
        var note2 = new Note
        {
            Title = "Python boucle for",
            Definition = "For est une structure de contrôle qui permet de répéter un bloc de code.",
            Example = "for i in range(10):",
            NotebookId = noteBook2.Id
        };
        var note3 = new Note
        {
            Title = "Java listes",
            Definition = "A list is a collection of elements that can be accessed by their index.",
            Example = "List<String> list = new ArrayList<>();",
            NotebookId = noteBook3.Id
        };

        context.AddRange(noteBook1, noteBook2, noteBook3);
        context.AddRange(note1, note2, note3);

        context.SaveChanges();
    }
}
