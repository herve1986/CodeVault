using Microsoft.EntityFrameworkCore;

namespace CodeVault.Infrastructure.Persistences.Configurations.Note
{
    public class NoteConfiguration : IEntityTypeConfiguration<Domain.Note>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Domain.Note> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title)
               .IsRequired();
            builder.Property(x => x.Example)
                .IsRequired(false);
            builder.Property(x => x.Definition)
                .IsRequired(false);
        }
    }
}
