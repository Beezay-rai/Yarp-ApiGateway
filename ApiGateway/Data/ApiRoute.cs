using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using ApiGateway.Data.Common;

namespace ApiGateway.Data;

public class ApiRoute : BaseAuditableEntity
{
    public string Name { get; set; }
    public int ClusterId { get; set; }
    public List<string> Methods { get; set; }
    public string Path { get; set; }
    [JsonIgnore]
    [ForeignKey(nameof(ClusterId))]
    public ApiCluster ApiCluster { get; set; }
    public ApiRouteConfig? ApiRouteConfig { get; set; }
    
}

public class ApiRouteConfig : BaseEntity
{
    public int RouteId { get; set; }
    public string Auth { get; set; }
    [ForeignKey(nameof(RouteId))]
    public ApiRoute ApiRoute { get; set; }

    public bool EnableLog { get; set; } = true;
}