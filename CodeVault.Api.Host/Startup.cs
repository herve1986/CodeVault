using CodeVault.Application.Notebooks;
using CodeVault.Application.Repositories;
using CodeVault.Application.Services;
using CodeVault.Application.Services.Interfaces;
using CodeVault.Infrastructure;
using CodeVault.Infrastructure.Common;
using CodeVault.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using System.Diagnostics;
using System.Reflection;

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
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(x =>
        {
            //https://localhost:7059/swagger

            x.CustomSchemaIds(type => type.ToString().Replace("+", "."));
            x.SwaggerDoc("v1", new OpenApiInfo
            {
                Title =
                    $"CodeVault API ({environment.EnvironmentName} {Assembly.GetExecutingAssembly().GetName().Version?.ToString(3)})",
                Version = "v1"
            });

            x.TagActionsBy(api => [api.GroupName ?? api.ActionDescriptor.RouteValues["controller"]]);
            x.DocInclusionPredicate((_, __) => true);

            x.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("oauth2", document)] = []
            });

            const string pathXmlDoc = "CodeVault.v1.Api";
            if (File.Exists(pathXmlDoc)) x.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, pathXmlDoc));
        });

        services.AddScoped<INotebookRepository, NotebookRepository>();
        services.AddScoped<INotebookService, NotebookService>();
        services.AddScoped<INoteRepository, NoteRepository>();
        services.AddScoped<INoteService, NoteService>();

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
