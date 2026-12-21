using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using __SOLUTION__.Core.UserAggregate;

namespace __SOLUTION__.Infrastructure.Data.Config;


public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("UserRoles").HasKey(k => k.Id);

        builder.HasIndex(x => new { x.UserId, x.RoleId })
            .IsUnique();

        builder.HasOne(p => p.User).WithMany(p => p.UserRoles);
        builder.HasOne(p => p.Role).WithMany();
    }
}
