namespace Aether.Crm.Domain.ValueObjects;

public class PageComponentId
{
    public Guid Value { get; }

    private PageComponentId(Guid value)
    {
        Value = value;
    }

    public static PageComponentId Of(Guid value)
    {
        return new PageComponentId(value);
    }
}
