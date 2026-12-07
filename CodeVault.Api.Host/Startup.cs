using Koala.Infrastructure.Persistences;
using System.Diagnostics;

namespace CodeVault.Api.Host;

public static class Startup
{


    [Conditional("RESETDB")]
    public static void ResetDatabase(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var services = scope.ServiceProvider;

        try
        {
            var dbContext = services.GetRequiredService<CodeVaultContext>();
            DbInitializer.Initialize(dbContext);
        }
        catch (Exception ex)
        {
            var logger = services.GetRequiredService<ILogger<Program>>();

            logger.LogError(ex, "An error occurred while seeding the database.");
        }
    }
}
