using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using ApiGateway.Data.Common;

namespace ApiGateway.Data;

public class ClusterDestination : BaseAuditableEntity
{
    public int ClusterId { get; set; }
    public string  Name { get; set; }
    public string DestinationAddress { get; set; }
    [ForeignKey(nameof(ClusterId))] 
    [JsonIgnore]
    public ApiCluster ApiCluster { get; set; }
}