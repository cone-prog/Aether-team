using Aether.Crm.Domain.Abstractions;
using Aether.Crm.Domain.ValueObjects;

namespace Aether.Crm.Domain.Models;

public class PageTemplate : Entity<PageTemplateId>
{
    public string LayoutJson { get; set; } = "{}";

    public string UserId { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }
}
