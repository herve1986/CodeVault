using Microsoft.EntityFrameworkCore;

namespace CodeVault.Infrastructure.Persistences.Configurations.Note
{
    public class NoteConfiguration : IEntityTypeConfiguration<Domain.Note>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Domain.Note> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title)
               .HasMaxLength(64)
               .IsRequired();
            builder.Property(x => x.Example)
                .HasMaxLength(2048)
                .IsRequired(false);
            builder.Property(x => x.Definition)
                .HasMaxLength(2048)
                .IsRequired(false);
        }
    }
}
