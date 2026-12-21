namespace __SOLUTION__.SharedKernel.Audit;

public class ChangedProperty
{
    public string Property { get; }
    public string? OldValue { get; }
    public string NewValue { get; set; }


    public ChangedProperty() {}

    public ChangedProperty(string property, string? oldValue, string newValue)
    {
        Property = property;
        OldValue = oldValue;
        NewValue = newValue;
    }
}