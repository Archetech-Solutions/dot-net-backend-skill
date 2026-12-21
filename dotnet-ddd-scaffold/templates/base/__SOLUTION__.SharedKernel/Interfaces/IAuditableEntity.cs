namespace __SOLUTION__.SharedKernel.Interfaces;

public interface IAuditableEntity
{
    public DateTimeOffset CreatedOn { get; set; }

    public string CreatedBy { get; set; }

    public DateTimeOffset? ModifiedOn { get; set; }

    string? ModifiedBy { get; set; }
}