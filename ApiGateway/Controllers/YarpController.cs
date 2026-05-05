using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Yarp.ReverseProxy.Configuration;

namespace ApiGateway.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class YarpController : ControllerBase
    {
        private readonly IProxyConfigProvider _proxyConfigProvider;

        public YarpController(IProxyConfigProvider proxyConfigProvider)
        {
            _proxyConfigProvider = proxyConfigProvider;
        }

        [HttpGet]
        public IActionResult GetProxyConfig()
        {
            var config  = _proxyConfigProvider.GetConfig();
            return Ok(config);  
            
        }
    }
}
