using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiGateway.Data;
using ApiGateway.Models;
using ApiGateway.Models.Common;
using ApiGateway.Services;
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceHub.Common;
using ServiceHub.Extensions;

namespace ApiGateway.Controllers;

[Route("api/v1/clusters")]
[ApiController]
public class ClusterController : ControllerBase
{
    private readonly IMapper _mapper;
    private readonly YarpService<ApiCluster> _yarpService;
    private readonly IValidator<ClusterConfigModel>  _clusterConfigValidator;

    public ClusterController(YarpService<ApiCluster> yarpService, IMapper mapper, IValidator<ClusterConfigModel> clusterConfigValidator)
    {
        _yarpService = yarpService;
        _mapper = mapper;
        _clusterConfigValidator = clusterConfigValidator;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery]PaginationRequest request)
    {
        var cluster = _yarpService.AsQueryable()
                    .Include(x => x.ClusterDestination);
        var data = await cluster.ToPaginatedListAsync(request);

        return Ok(new ApiResponseModel<PaginatedResponse<ApiCluster>> { Status = true, Data = data, Message = "Clusters retrieved successfully" });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetClusterById(int id)
    {
        // var data = await _yarpService.GetByIdAsync(id);
        var data =await  _yarpService.AsQueryable()
            .Include(x => x.ClusterDestination).FirstOrDefaultAsync(c => c.Id == id); // <-- filter by id

        if (data == null)
            return NotFound(new ApiResponseModel { Status = false, Message = $"No Cluster with ID: {id}" });

        return Ok(new ApiResponseModel<ApiCluster> { Status = true, Data = data, Message = "Cluster retrieved successfully" });
    }

    [HttpPost]
    public async Task<IActionResult> CreateCluster([FromBody] ClusterConfigModel model)
    {
       var stat=await _clusterConfigValidator.ValidateAsync(model);
       if (!stat.IsValid)
       {
           return BadRequest(new ApiResponseModel()
           {
               Message = stat.Errors.FirstOrDefault().ToString(),
           });
       }
        var data = _mapper.Map<ApiCluster>(model);
        await _yarpService.AddAsync(data);
        await _yarpService.SaveChangesAsync();

        return Ok(new ApiResponseModel<ApiCluster> { Status = true, Data = data, Message = "Cluster created successfully" });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCluster(int id, [FromBody] ClusterConfigModel model)
    {
        var existingCluster = await _yarpService.AsQueryable()
            .Include(c => c.ClusterDestination) 
            .FirstOrDefaultAsync(c => c.Id == id);

        if (existingCluster == null)
            return NotFound(new ApiResponseModel { Status = false, Message = $"No Cluster with ID: {id}" });

        existingCluster.ClusterDestination.Clear();

        // // Map new destinations from model
        // if (model.ClusterDestination != null && model.ClusterDestination.Any())
        // {
        //     existingCluster.ClusterDestination = model.ClusterDestination
        //         .Select(d => new ClusterDestination
        //         {
        //             
        //             DestinationAddress = d.DestinationAddress,
        //             // map other properties if any
        //         }).ToList();
        // }

        _mapper.Map(model, existingCluster);

        _yarpService.Update(existingCluster);
        await _yarpService.SaveChangesAsync();

        return Ok(new ApiResponseModel<ApiCluster> 
        { 
            Status = true, 
            Data = existingCluster, 
            Message = "Cluster updated successfully" 
        });
    }


    // [HttpPatch("{id}")]
    // public async Task<IActionResult> PatchCluster(string id, [FromBody] JsonPatchDocument<ClusterConfigModel> patchDoc)
    // {
    //     if (patchDoc == null)
    //         return BadRequest(new ApiResponseModel { Status = false, Message = "Invalid patch document" });
    //
    //     var existingCluster = await _yarpService.GetByIdAsync(id);
    //     if (existingCluster == null)
    //         return NotFound(new ApiResponseModel { Status = false, Message = $"No Cluster with ID: {id}" });
    //
    //     var clusterToPatch = _mapper.Map<ClusterConfigModel>(existingCluster);
    //     patchDoc.ApplyTo(clusterToPatch, ModelState);
    //
    //     if (!ModelState.IsValid)
    //         return BadRequest(new ApiResponseModel { Status = false, Message = "Invalid patch data" });
    //
    //     _mapper.Map(clusterToPatch, existingCluster);
    //      _yarpService.Update(existingCluster);
    //     await _yarpService.SaveChangesAsync();
    //
    //     return Ok(new ApiResponseModel<Cluster> { Status = true, Data = existingCluster, Message = "Cluster patched successfully" });
    // }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCluster(string id)
    {
        var existingCluster = await _yarpService.GetByIdAsync(id);
        if (existingCluster == null)
            return NotFound(new ApiResponseModel { Status = false, Message = $"No Cluster with ID: {id}" });

        _yarpService.Remove(existingCluster);
        await _yarpService.SaveChangesAsync();

        return Ok(new ApiResponseModel { Status = true, Message = "Cluster deleted successfully" });
    }
}
