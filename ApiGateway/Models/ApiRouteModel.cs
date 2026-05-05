using System.Collections.Generic;

namespace ApiGateway.Models;

public class ApiRouteModel
{
    public string Name { get; set; }
    public int ClusterId { get; set; }
    public List<string> Methods { get; set; }
    public string Path { get; set; }
}

public class ApiRouteConfigModel
{
    public string Auth { get; set; }
    public bool EnableLog { get; set; } = true;
}


public class GetApiRouteConfigModel : ApiRouteConfigModel
{
    public string Path { get; set; }
}


