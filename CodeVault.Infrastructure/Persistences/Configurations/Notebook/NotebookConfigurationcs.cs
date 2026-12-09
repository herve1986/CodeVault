
using Microsoft.EntityFrameworkCore;

namespace CodeVault.Infrastructure.Persistences.Configurations.Notebook;

public class NotebookConfigurationcs : IEntityTypeConfiguration<Domain.Notebook>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Domain.Notebook> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name)
           .HasMaxLength(64)
           .IsRequired();
        builder.
            HasMany(x => x.Notes)
           .WithOne(x => x.Notebook)
           .HasForeignKey(x => x.NotebookId)
           .OnDelete(DeleteBehavior.Cascade);
    }
}
