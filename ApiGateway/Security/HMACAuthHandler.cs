using System;
using System.IO;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using ApiGateway.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace ApiGateway.Security;

public class HmacAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly HttpClient _client;

    public HmacAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger,
        UrlEncoder encoder, ISystemClock clock, IHttpClientFactory factory) : base(options, logger, encoder, clock)
    {
        _client = factory.CreateClient("CoreProcessor");
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.ContainsKey("Authorization"))
        {
            return await Task.FromResult(AuthenticateResult.Fail("Missing Authorization Header"));
        }

        Request.Headers.TryGetValue("x-api-key", out var apiKeyFromHeader);
        if (string.IsNullOrEmpty(apiKeyFromHeader))
            return await Task.FromResult(AuthenticateResult.Fail("Missing Api Key Header !"));
        var authorizationHeader = Request.Headers["Authorization"].ToString();

        if (!authorizationHeader.StartsWith("HMAC ", StringComparison.OrdinalIgnoreCase))
        {
            return await Task.FromResult(AuthenticateResult.Fail("Authorization header does not start with 'HMAC'"));
        }

        var token = authorizationHeader.Replace("HMAC ", "");
        var splited = token.Split(':');
        if (splited.Length != 3)
            return AuthenticateResult.Fail("Missing  required headers");

        var apiKey = splited[0];

        var apiAuthRequest = new HttpRequestMessage();
        apiAuthRequest.Method = HttpMethod.Post;
        Request.EnableBuffering();
        using var reader = new StreamReader(Request.Body, Encoding.UTF8, leaveOpen: true);
        var requestBody = await reader.ReadToEndAsync();
        Request.Body.Position = 0;
        var loginModel = new ApiUserValidateModel()
        {
            ApiKey = apiKey,
            AuthType = "HMAC",
            Token = authorizationHeader,
            Body = requestBody
        };
        apiAuthRequest.Content =
            new StringContent(JsonConvert.SerializeObject(loginModel), Encoding.UTF8, "application/json");
        apiAuthRequest.RequestUri = new Uri("auth/validate-api-user", UriKind.Relative);
        apiAuthRequest.Headers.Add("Authorization", authorizationHeader);

        var httpResponseMessage = await _client.SendAsync(apiAuthRequest);

        if (httpResponseMessage.IsSuccessStatusCode)
        {
            var claims = new[]
            {
                new Claim("auth-type", "HMAC")
            };
            var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(claims, "HMAC"));

            return await Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(claimsPrincipal, "HMAC")));
        }


        return await Task.FromResult(AuthenticateResult.Fail("Invalid Token ! "));
    }
}