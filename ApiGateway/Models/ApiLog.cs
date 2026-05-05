using System;

namespace ApiGateway.Models;

public class ApiLog
{
    public int Id { get; set; }
    public string IpAddress { get; set; }
    public string Path { get; set; }
    public string Request { get; set; }
    public string Response { get; set; }
    public DateTimeOffset? CreatedOn { get; set; }
    public int ApiKeyId { get; set; }
    public string HttpsStatusCode { get; set; }
    public string ApiLogId { get; set; }
    public string Method { get; set; }
    public DateTimeOffset? RespondedTime { get; set; }
    public Guid? ClientId { get; set; }

}