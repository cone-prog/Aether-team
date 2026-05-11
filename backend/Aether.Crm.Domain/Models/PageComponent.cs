using Aether.Crm.Domain.Abstractions;
using Aether.Crm.Domain.ValueObjects;

namespace Aether.Crm.Domain.Models;

public class PageComponent : Entity<PageComponentId>
{
    public PageId PageId { get; set; } = null!;

    public Page Page { get; set; } = null!;

    public ComponentDefinitionId ComponentDefinitionId { get; set; } = null!;

    public ComponentDefinition ComponentDefinition { get; set; } = null!;

    public string LayoutJson { get; set; } = "{}";

    public string ConfigJson { get; set; } = "{}";

    public string StylesJson { get; set; } = "{}";

    public string DataSourceJson { get; set; } = "[]";

    public int Order { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
