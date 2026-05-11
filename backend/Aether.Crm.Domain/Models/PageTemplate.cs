using Aether.Crm.Domain.Abstractions;
using Aether.Crm.Domain.ValueObjects;

namespace Aether.Crm.Domain.Models;

public class PageTemplate : Entity<PageTemplateId>
{
    public string Name { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string Category { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public string DefaultLayoutJson { get; set; } = "{}";

    public string DefaultConfigJson { get; set; } = "{}";

    public string DefaultStylesJson { get; set; } = "{}";

    public string DefaultDataSourceJson { get; set; } = "[]";

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public List<PageComponent> PageComponents { get; set; } = [];
}
