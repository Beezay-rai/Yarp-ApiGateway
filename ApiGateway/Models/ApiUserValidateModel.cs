namespace ApiGateway.Models;

public class ApiUserValidateModel
{
    public string ApiKey { get; set; }
    public string AuthType { get; set; }
    public string Scopes { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string Body { get; set; }
    public string timestamp { get; set; }
    public string Token { get; set; }
}

public class ApiUserValidateResponseModel
{
    public bool Status { get; set; }
    public string Message { get; set; }
}