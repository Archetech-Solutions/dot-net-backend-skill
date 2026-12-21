using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using __SOLUTION__.Infrastructure.Data.Models.Users;

namespace __SOLUTION__.Infrastructure.Data.Config.Views;

public class UserIncludeRoleConfiguration : IEntityTypeConfiguration<UserIncludeRole>
{
    public void Configure(EntityTypeBuilder<UserIncludeRole> builder)
    {
        builder.ToView(Constants.MigrationConstants.Views.User.UserIncludeRole)
            .HasNoKey();
    }
}
