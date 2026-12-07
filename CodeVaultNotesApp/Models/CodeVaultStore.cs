using System;
using System.Collections.Generic;
using System.Linq;

namespace BlazorApp.Models;

public static class CodeVaultStore
{
    public static List<string> Languages { get; } = new()
    {
        "C#",
        "JavaScript",
        "Python",
        "SQL",
        "HTML/CSS"
    };

    public static List<CodeNoteModel> Notes { get; } = new()
    {
        new CodeNoteModel
        {
            Language = "C#",
            Title = "Constructeur",
            Example = "public class Utilisateur\n{\n    public string Nom { get; set; }\n\n    public Utilisateur(string nom)\n    {\n        Nom = nom;\n    }\n}",
            Definition = "Un constructeur est une méthode spéciale appelée lors de la création d'un objet. Il sert à initialiser les données utiles immédiatement.",
            IsFavorite = true,
            UpdatedAt = DateTime.Now.AddDays(-2)
        },
        new CodeNoteModel
        {
            Language = "C#",
            Title = "Injection de dépendance",
            Example = "public class ServiceUtilisateur\n{\n    private readonly ILogger logger;\n\n    public ServiceUtilisateur(ILogger logger)\n    {\n        this.logger = logger;\n    }\n}",
            Definition = "L'injection de dépendance consiste à fournir à une classe les objets dont elle dépend, au lieu de les créer elle-même.",
            UpdatedAt = DateTime.Now.AddDays(-1)
        },
        new CodeNoteModel
        {
            Language = "JavaScript",
            Title = "Promise",
            Example = "fetch('/api/data')\n  .then(response => response.json())\n  .then(data => console.log(data));",
            Definition = "Une Promise représente le résultat futur d'une opération asynchrone.",
            UpdatedAt = DateTime.Now.AddDays(-4)
        },
        new CodeNoteModel
        {
            Language = "SQL",
            Title = "LEFT JOIN",
            Example = "SELECT c.Name, o.Id\nFROM Customers c\nLEFT JOIN Orders o ON c.Id = o.CustomerId;",
            Definition = "LEFT JOIN retourne toutes les lignes de la table de gauche, même si aucune correspondance n'existe à droite.",
            UpdatedAt = DateTime.Now.AddDays(-5)
        }
    };

    public static CodeNoteModel? GetById(Guid id)
    {
        return Notes.FirstOrDefault(x => x.Id == id);
    }
}