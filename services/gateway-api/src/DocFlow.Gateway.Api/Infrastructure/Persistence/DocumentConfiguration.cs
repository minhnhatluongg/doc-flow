using DocFlow.Gateway.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Gateway.Api.Infrastructure.Persistence
{
    public sealed class DocumentConfiguration : IEntityTypeConfiguration<Document>
    {
        public void Configure(EntityTypeBuilder<Document> builder)
        {
            builder.HasKey(d => d.Id);
            builder.Property(d => d.Id).ValueGeneratedNever();

            builder.Property(d => d.OriginalFileName).HasMaxLength(255);
            builder.Property(d => d.ContentType).HasMaxLength(100);
            builder.Property(d => d.Sha256).HasMaxLength(64).IsFixedLength();
            builder.Property(d => d.StorageKey).HasMaxLength(500);
            builder.Property(d => d.Status).HasConversion<string>().HasMaxLength(20);

            builder.HasIndex(d => d.Sha256).IsUnique();
        }
    }
}
