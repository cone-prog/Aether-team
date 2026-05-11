namespace Aether.Crm.Domain.ValueObjects;

public class PageId
{
    public Guid Value { get; }

    private PageId(Guid value)
    {
        Value = value;
    }

    public static PageId Of(Guid value)
    {
        return new PageId(value);
    }
}
