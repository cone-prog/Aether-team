using System.Dynamic;
using System.Text.Json;

namespace Aether.Crm.Application.Dtos;

public class ComponentDefinitionResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
    public string Category { get; set; }
    public bool IsActive { get; set; }
    public JsonElement DefaultLayout { get; set; }
    public JsonElement DefaultConfig { get; set; }
    public JsonElement DefaultStyles { get; set; }
    public JsonElement DefaultDataSource { get; set; }
}
