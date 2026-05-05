using System;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ApiGateway.Security
{
    public class BasicAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public BasicAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
            : base(options, logger, encoder)
        {
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.ContainsKey("Authorization"))
            {
                return await Task.FromResult( AuthenticateResult.Fail("Missing Authorization Header"));
            }
            var authorizationHeader = Request.Headers["Authorization"].ToString();

            // If authorization header doesn't start with basic, throw no result.
            if (!authorizationHeader.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
            {
                return await Task.FromResult(AuthenticateResult.Fail("Authorization header does not start with 'Basic'"));
            }
            var authBase64Decoded = Encoding.UTF8.GetString(Convert.FromBase64String(authorizationHeader.Replace("Basic ", "", StringComparison.OrdinalIgnoreCase)));
            var array = authBase64Decoded.Split(":");
            if (array.Length != 2 || array[0] != "Bijay" || array[1] != "1234")
            {
                return await Task.FromResult(AuthenticateResult.Fail("Invalid Credentials !"));

            }
            var claims = new[] {
                new Claim(ClaimTypes.Name, "Bijay")
            };
            var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(claims, "BasicAuthes"));
            return await Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(claimsPrincipal, "BasicAuth")));
        }
    }

    public static class GetAuthValue
    {

        public static string GenerateAuthToken(HttpContext context)
        {
            if (context.User.Identity.IsAuthenticated)
            {
                return "1234";
            }
            return "";
        }
    }
}
