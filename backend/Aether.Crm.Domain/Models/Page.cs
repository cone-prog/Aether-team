using Aether.Crm.Domain.Abstractions;
using Aether.Crm.Domain.ValueObjects;

namespace Aether.Crm.Domain.Models;

public class Page : Entity<PageId>
{
    public CrmProjectId ProjectId { get; set; } = null!;

    public CrmProject Project { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int Order { get; set; }

    public string GlobalSettingsJson { get; set; } = "{}";

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }

    public List<PageComponent> Components { get; set; } = [];
}
