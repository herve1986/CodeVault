using CodeVault.Infrastructure.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using System.Reflection;

namespace CodeVault.Infrastructure;

public sealed class CodeVaultContext(DbContextOptions<CodeVaultContext> options) : DbContext(options), IDataContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    public IExecutionStrategy CreateExecutionStrategy()
        => Database.CreateExecutionStrategy();

    public Task<IDbContextTransaction> BeginTransaction(CancellationToken cancellationToken = default)
        => Database.BeginTransactionAsync(cancellationToken);

    public ChangeTracker GetChangeTracker()
        => ChangeTracker;
}
