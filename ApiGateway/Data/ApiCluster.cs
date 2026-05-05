using System.Collections.Generic;
using ApiGateway.Data.Common;

namespace ApiGateway.Data;

public class ApiCluster :BaseAuditableEntity
{
    public string Name { get; set; }
    public List<ClusterDestination> ClusterDestination { get; set; }
}