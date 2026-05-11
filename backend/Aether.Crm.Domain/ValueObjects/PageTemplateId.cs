namespace Aether.Crm.Domain.ValueObjects;

public class PageTemplateId
{
    public Guid Value { get; }

    private PageTemplateId(Guid value)
    {
        Value = value;
    }

    public static PageTemplateId Of(Guid value)
    {
        return new PageTemplateId(value);
    }
}
