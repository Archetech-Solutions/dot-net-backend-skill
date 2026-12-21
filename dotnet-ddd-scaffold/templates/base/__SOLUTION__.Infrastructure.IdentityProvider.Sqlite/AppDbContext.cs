using Microsoft.EntityFrameworkCore;

namespace __SOLUTION__.Infrastructure.IdentityProvider.Sqlite;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=user-mock.sqlite")
            .EnableSensitiveDataLogging();
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserRole>().HasKey(ur => new { ur.UserId, ur.RoleId });
    }

    public static void InitializeDatabase()
    {
        using var db = new AppDbContext();
        db.Database.EnsureCreated();
    }
    public static void Seed()
    {
        using var db = new AppDbContext();
        var roles = __SOLUTION__.Core.UserAggregate.Role.AllRoles.Select(x => x.Value).ToArray();

        var id = 1;
        foreach (var roleValue in roles)
        {
            if (!db.Roles.Any(r => r.Value == roleValue))
            {
                var role = __SOLUTION__.Core.UserAggregate.Role.AllRoles.First(x => x.Value == roleValue);

                var RoleToAdd = new Role
                {
                    Id = role.Id,
                    Name = role.Name,
                    Description = role.Description,
                    Value = role.Value
                };

                _ = db.Roles.Add(RoleToAdd);
                id++;
            }
        }

        db.SaveChanges();

        if (!db.Users.Any())
        {
            var userId = Guid.NewGuid();
            db.Users.Add(new User() { Id = userId, Email = "__ADMIN_EMAIL__" });

            var roleId = db.Roles.First(x => x.Value == __SOLUTION__.Core.UserAggregate.Role.Administrator.Value).Id;
            db.UserRoles.Add(new UserRole() { Id = Guid.NewGuid(), UserId = userId, RoleId = roleId });

            roleId = db.Roles.First(x => x.Value == __SOLUTION__.Core.UserAggregate.Role.Developer.Value).Id;
            db.UserRoles.Add(new UserRole() { Id = Guid.NewGuid(), UserId = userId, RoleId = roleId });
        }


        db.SaveChanges();
    }
}