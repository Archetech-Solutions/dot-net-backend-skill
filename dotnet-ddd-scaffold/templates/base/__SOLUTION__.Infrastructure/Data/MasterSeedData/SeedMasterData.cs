using Microsoft.EntityFrameworkCore;

namespace __SOLUTION__.Infrastructure.Data.MasterSeedData;

public static class SeedMasterData
{
    public static readonly DateTime SeedDate = new(2024, 9, 1, 11, 10, 23, 59, DateTimeKind.Unspecified);

    public static void Seed(this ModelBuilder modelBuilder)
    {
        //modelBuilder.SeedCore();
        modelBuilder.SeedRole(SeedDate);
    }
}
