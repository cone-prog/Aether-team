namespace Aether.Crm.Domain.ValueObjects;

public class CrmProjectId
{
    public Guid Value { get; }

    private CrmProjectId(Guid value)
    {
        Value = value;
    }

    public static CrmProjectId Of(Guid value)
    {
        return new CrmProjectId(value);
    }
}
