using System.Text.Json.Serialization;

namespace ApiGateway.Models.Common;

public class ApiResponseModel
{
    [JsonPropertyOrder(0)]
    public bool Status { get; set; }
    [JsonPropertyOrder(1)]
    public string Message { get; set; }
}

public class ApiResponseModel<T> : ApiResponseModel
{
    [JsonPropertyOrder(2)]
    public T Data { get; set; }
}