
using CodeVault.Domain;
using Microsoft.EntityFrameworkCore;


namespace Koala.Infrastructure.Persistences;

public static class DbInitializer
{
    public static void Initialize(DbContext context)
    {
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        var noteBook = new Notebook { Name = "Default Notebook" };

        context.SaveChanges();
    }
}
