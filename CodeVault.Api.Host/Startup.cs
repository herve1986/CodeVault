using CodeVault.Application.Notebooks;
using CodeVault.Application.Services;
using CodeVault.Application.Services.Interfaces;
using CodeVault.Infrastructure;
using CodeVault.Infrastructure.Common;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using CodeVault.Infrastructure.Repositories;

namespace CodeVault.Api.Host;

public static class Startup
{
    public static IServiceCollection ConfigureServices(this IServiceCollection services, IConfiguration configuration,
      IWebHostEnvironment environment)
    {
        services.AddControllers();
        services.AddDbContext<IDataContext, CodeVaultContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("LocalWindowsConnection"))
                .EnableSensitiveDataLogging(true);
        });

        services.AddScoped<INotebookRepository, NotebookRepository>();
        services.AddScoped<INotebookService, NotebookService>();

        return services;
    }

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
