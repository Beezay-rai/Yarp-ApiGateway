using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ApiGateway.Data.Common;

public class BaseEntity
{
    [Key] 
    [JsonPropertyOrder(0)] 
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
    public int Id { get; set; }
}
public class BaseAuditableEntity:BaseEntity
{
    public bool Deleted_Status { get; set; }
    public DateTime Deleted_date { get; set; }
    public string? Deleted_By { get; set; }
    public string? Created_By { get; set; }
    public DateTime Created_date { get; set; } = DateTime.UtcNow;

    public string? Updated_By { get; set; }
    public DateTime Updated_Date { get; set; }
}

