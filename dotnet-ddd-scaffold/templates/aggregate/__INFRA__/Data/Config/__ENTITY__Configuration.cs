using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using __CORE__.__ENTITY__Aggregate;

namespace __INFRA__.Data.Config;

// Configure every property explicitly: table, key, lengths, required, indexes.
public class __ENTITY__Configuration : IEntityTypeConfiguration<__ENTITY__>
{
    public void Configure(EntityTypeBuilder<__ENTITY__> builder)
    {
        builder.ToTable("__ENTITIES__");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.GuidId)
            .IsRequired()
            .HasDefaultValueSql("newid()");

        builder.Property(p => p.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.HasIndex(p => p.Name)
            .IsUnique();

        builder.Property(p => p.IsActive)
            .IsRequired();
    }
}
