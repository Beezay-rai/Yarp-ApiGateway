using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Serilog;
using Yarp.ReverseProxy.Model;
using Yarp.ReverseProxy.Transforms;

namespace ApiGateway.Services
{
    public class CustomRequestTransformer : RequestTransform
    {
        private readonly ILogger _logger;

        public CustomRequestTransformer(ILogger logger)
        {
            _logger = logger;
        }

        public override async ValueTask ApplyAsync(RequestTransformContext context)
        {
            context.HttpContext.Request.EnableBuffering();
            using var reader = new StreamReader(context.HttpContext.Request.Body);
            var body = await reader.ReadToEndAsync() ?? "";
            context.HttpContext.Request.Body.Position = 0;

            var proxyFeature = context.HttpContext.Features.Get<IReverseProxyFeature>();
            
            var yarpRoute = proxyFeature.Route;
            var proxied = proxyFeature.ProxiedDestination;
            var destinationName = proxied?.DestinationId ?? "unknown-destination";
            var destinationAddress = proxied?.Model?.Config.Address ?? "unknown-address";
            var method = context.HttpContext.Request.Method;
            var route = context.HttpContext.Request.Path;

            _logger.Information(
                "Proxying request: Method : \"{Method}\",  DestinationName : \"{DestName}\", DestinationAddress : \"{DestAddress}\", DestinationPath : \"{Path}\", Body : \"{Body}\"",
                method, destinationName, destinationAddress,route, body
            );
        }
    }

    public class CustomResponseTransformer : ResponseTransform
    {
        private readonly ILogger _logger;

        public CustomResponseTransformer(ILogger logger)
        {
            _logger = logger;
        }
        public override async ValueTask ApplyAsync(ResponseTransformContext context)
        {
            try
            {
                if (context.ProxyResponse != null)
                {
                    var responseBody = await context.ProxyResponse.Content.ReadAsStringAsync();
                    _logger.Information(
                        "Received proxy response: StatusCode: \"{StatusCode}\", Body: \"{ResponseBody}\"",
                        context.ProxyResponse.StatusCode,
                        JsonConvert.SerializeObject(responseBody));
                }
                else
                {
                    _logger.Warning("No proxy response available (possibly no connection made).");
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.Error(ex, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Unexpected error during response transformation.");
            }
        }
    }
}