using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using __SOLUTION__.Core.UserAggregate;
using __SOLUTION__.Core.UserAggregate.ValueObjects;

namespace __SOLUTION__.Infrastructure.Data.Config;


public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {

        builder.Property(t => t.DisplayName)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(t => t.EmailAddress)
            .HasMaxLength(255)
            .IsRequired()
            .HasConversion(x => x.Value, x => EmailAddress.Create(x).Value);

        builder.Property(t => t.ExternalId)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(t => t.EmailAddress)
            .IsUnique();

        builder.HasIndex(t => t.ExternalId)
            .IsUnique();

        builder.HasMany(e => e.UserRoles)
            .WithOne(e => e.User);

    }
}
