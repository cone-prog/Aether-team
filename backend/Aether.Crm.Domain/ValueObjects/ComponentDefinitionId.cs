
namespace Aether.Crm.Domain.ValueObjects;

public class ComponentDefinitionId
{
    public Guid Value { get; }

    private ComponentDefinitionId(Guid value)
    {
        Value = value;
    }

    public static ComponentDefinitionId Of(Guid value)
    {
        return new ComponentDefinitionId(value);
    }
}
