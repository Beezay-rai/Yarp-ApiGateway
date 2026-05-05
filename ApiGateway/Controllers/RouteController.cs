using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiGateway.Data;
using ApiGateway.Models;
using ApiGateway.Models.Common;
using ApiGateway.Repository.Common;
using ApiGateway.Services;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using ServiceHub.Common;

namespace ApiGateway.Controllers;

[Route("api/v1/routes")]
[ApiController]
public class RouteController : ControllerBase
{
    private readonly YarpService<ApiRoute> _yarpService;
    private readonly IGenericRepository<ApiRouteConfig> _routeConfigRepository;
    private readonly IMapper _mapper;

    public RouteController(YarpService<ApiRoute> yarpService, IMapper mapper, IGenericRepository<ApiRouteConfig> routeConfigRepository)
    {
        _yarpService = yarpService;
        _mapper = mapper;
        _routeConfigRepository = routeConfigRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int page=1, int pageSize=10)
    {
        var routes = await _yarpService.GetAllAsync(new PaginationRequest()
        {
            Page = page,
            PageSize = pageSize,    
            
        });
        
        return Ok(new ApiResponseModel<PaginatedResponse<ApiRoute>> { Status = true, Data = routes, Message = "Routes retrieved successfully" });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetRouteById(int id)
    {
        var route = await _yarpService.GetByIdAsync(id);
        if (route == null)
            return NotFound(new ApiResponseModel { Status = false, Message = $"No route with ID: {id}" });

        return Ok(new ApiResponseModel<ApiRoute> { Status = true, Data = route, Message = "Route retrieved successfully" });
    }

    [HttpPost]
    public async Task<IActionResult> CreateRoute([FromBody] ApiRouteModel apiRoute)
    {
        var data = _mapper.Map<ApiRoute>(apiRoute);
        await _yarpService.AddAsync(data);
        await _yarpService.SaveChangesAsync();

        return Ok(new ApiResponseModel<ApiRoute> { Status = true, Data = data, Message = "Route created successfully" });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRoute(int id, [FromBody] ApiRouteModel apiRoute)
    {
        var existingRoute = await _yarpService.GetByIdAsync(id);
        if (existingRoute == null)
            return NotFound(new ApiResponseModel { Status = false, Message = $"No route with ID: {id}" });

        _mapper.Map(apiRoute, existingRoute);
         _yarpService.Update(existingRoute);
        await _yarpService.SaveChangesAsync();

        return Ok(new ApiResponseModel<ApiRoute> { Status = true, Data = existingRoute, Message = "Route updated successfully" });
    }

    

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoute(string id)
    {
        var existingRoute = await _yarpService.GetByIdAsync(id);
        if (existingRoute == null)
            return NotFound(new ApiResponseModel { Status = false, Message = $"No route with ID: {id}" });

         _yarpService.Remove(existingRoute);
        await _yarpService.SaveChangesAsync();

        return Ok(new ApiResponseModel { Status = true, Message = "Route deleted successfully" });
    }
    
    
    
    [HttpPost("{route_id}/configure")]
    public async Task<IActionResult> ConfigureRoute(
        int route_id,
        [FromBody] ApiRouteConfigModel apiRouteConfigModel)
    {
        var existingRoute = await _yarpService.GetByIdAsync(route_id);
        if (existingRoute == null)
            return NotFound(new ApiResponseModel { Status = false, Message = $"No route with ID: {route_id}" });

        var routeConfig = await _routeConfigRepository.AsQueryable()
            .FirstOrDefaultAsync(x => x.RouteId == route_id);

        if (routeConfig == null)
        {
            routeConfig = _mapper.Map<ApiRouteConfig>(apiRouteConfigModel);
            routeConfig.RouteId = route_id; 
            await _routeConfigRepository.AddAsync(routeConfig);
        }
        else
        {
            _mapper.Map(apiRouteConfigModel, routeConfig); 
            _routeConfigRepository.Update(routeConfig);
           
        }
        await _routeConfigRepository.SaveChangesAsync();

        await _yarpService.SaveChangesAsync();

        return Ok(new ApiResponseModel
        {
            Status = true,
            // Data = existingRoute,
            Message = "Route configuration saved successfully"
        });
    }
    
    
    
    [HttpGet("{route_id}/configure")]
    public async Task<IActionResult> GetRouteConfiguration(
        int route_id
        )
    {
        var existingRoute = await _yarpService.GetByIdAsync(route_id);
        if (existingRoute == null)
            return NotFound(new ApiResponseModel { Status = false, Message = $"No route with ID: {route_id}" });

        var routeConfig = await _routeConfigRepository.AsQueryable()
            .FirstOrDefaultAsync(x => x.RouteId == route_id);
        if (routeConfig is null)
        {
            return Ok(new ApiResponseModel<GetApiRouteConfigModel>
            {
                Status = true,
                Data = new GetApiRouteConfigModel()
                {
                    Path = existingRoute.Path,
                },
                Message = "Route configuration retrieved successfully !"
            });
        }
           

        var model = _mapper.Map<GetApiRouteConfigModel>(routeConfig);
        model.Path = existingRoute.Path;
        return Ok(new ApiResponseModel<GetApiRouteConfigModel>
        {
            Status = true,
            Data = model,
            Message = "Route configuration retrieved successfully !"
        });
    }


}
