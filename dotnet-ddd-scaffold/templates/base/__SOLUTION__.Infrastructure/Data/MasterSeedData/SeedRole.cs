using Microsoft.EntityFrameworkCore;
using __SOLUTION__.Core.UserAggregate;

namespace __SOLUTION__.Infrastructure.Data.MasterSeedData;

public static partial class SeedMaster
{
    public static ModelBuilder SeedRole(this ModelBuilder modelBuilder, DateTime date)
    {
        var entities = Role.AllRoles;

        entities.ForEach(e =>
        {
            e.CreatedBy = "Seed Data";
            e.ModifiedBy = "Seed Data";
            e.CreatedOn = date;
            e.ModifiedOn = date;
        });

        modelBuilder.Entity<Role>().HasData(entities);

        return modelBuilder;
    }
}
