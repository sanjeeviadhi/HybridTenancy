using HybridTenancy.Shared.Enums;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

public class TenantInfo
{
    [SwaggerSchema(ReadOnly = true)]
    public Guid? TenantId { get; set; }
    public string? Identifier { get; set; }

    [SwaggerSchema(Description = "Required for Isolated DB only")]
    public string IpAddress { get; set; } = string.Empty;

    [SwaggerSchema(Description = "Required for Isolated DB only")]
    public string UserName { get; set; } = string.Empty;

    [SwaggerSchema(Description = "Required for Isolated DB only")]
    public string Password { get; set; } = string.Empty;

    [SwaggerSchema(ReadOnly = true)]
    public string? ConnectionString { get; set; }

    public TenantMode? Mode { get; set; }

    [SwaggerSchema(ReadOnly = true)]
    public DateTime? ValidTill { get; set; }

    [SwaggerSchema(ReadOnly = true)]
    public DateTime? CreatedOn { get; set; }

    [JsonPropertyName("duration")]
    [NotMapped]
    public string? Duration { get; set; }
}
