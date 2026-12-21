using System.Text.Json;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using __SOLUTION__.SharedKernel.Audit;

namespace __SOLUTION__.Infrastructure.__X__.Data.Config;

internal class AuditEntryConfiguration : IEntityTypeConfiguration<AuditLogEntry>
{
    public void Configure(EntityTypeBuilder<AuditLogEntry> builder)
    {
        builder.ToTable("Audit");

        builder.Property(p => p.Changes)
           .HasConversion(value => JsonSerializer.Serialize(value.ToList(), new JsonSerializerOptions()),
                          serializedValue => JsonSerializer.Deserialize<List<ChangedProperty>>(serializedValue, new JsonSerializerOptions()) ??
                                           new List<ChangedProperty>(),
                          new ValueComparer<List<ChangedProperty>>(
                              (c1, c2) => IsEqual(c1, c2),
                              c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                              c => c.ToList()
                              )
           );

        builder.Property(p => p.EntityName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.ActionType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.TimeStamp)
            .IsRequired();

        builder.Property(p => p.Username)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.CorrelationId)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.EntityId)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.KeyValues)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.OldValues)
            .IsRequired(false);

        builder.Property(p => p.NewValues)
            .IsRequired(false);
    }

    private static bool IsEqual(List<ChangedProperty>? c1, List<ChangedProperty>? c2)
    {
        if (c1 == null && c2 == null)
            return true;
        if (c1 is null || c2 is null)
            return false;

        return c1.SequenceEqual(c2);
    }
}
