using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using __SOLUTION__.SharedKernel;

namespace __SOLUTION__.Infrastructure.Data.Config;

public abstract class BaseEntityTypeConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
    where TEntity : EntityBase<Guid>
{
    public virtual void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(p => p.Id)
            .IsRequired()
            .HasDefaultValueSql("newid()");
    }
}
