using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ApiGateway.Models
{
    public class ClusterDestinationConfigModel
    {
        public string Name { get; set; }
        public string DestinationAddress { get; set; }
    }
    

    public class ClusterConfigModel
    {
        public string Name { get; set; }
        // public Dictionary<string, string> DestinationAddress { get; set; }
        public List<ClusterDestinationConfigModel> ClusterDestination { get; set; }

    }
}
