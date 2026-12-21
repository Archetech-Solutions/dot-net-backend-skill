using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using __SOLUTION__.Infrastructure.__X__.Data.Models.AuditLogEntry;

namespace __SOLUTION__.Infrastructure.__X__.Data.Config.Views;

public class AuditLogEntryFullConfiguration : IEntityTypeConfiguration<AuditLogEntryFull>
{
    public void Configure(EntityTypeBuilder<AuditLogEntryFull> builder)
    {
        builder.ToView(Constants.MigrationConstants.Views.AuditLogEntry.AuditLogEntryFull)
            .HasNoKey();

        builder.Property(t => t.EntityName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.ActionType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.Username)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.CorrelationId)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(t => t.EntityId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.KeyValues)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(t => t.Changes)
            .IsRequired();

        builder.Property(t => t.TimeStamp)
            .IsRequired();

        builder.Property(t => t.NewValues)
            .IsRequired();

        builder.Property(t => t.OldValues)
            .IsRequired();
    }
}
