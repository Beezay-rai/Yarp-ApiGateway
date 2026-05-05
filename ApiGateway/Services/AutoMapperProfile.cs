using System;
using System.Collections.Generic;
using System.Linq;
using ApiGateway.Data;
using ApiGateway.Models;
using AutoMapper;
using Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http;
using Yarp.ReverseProxy.Configuration;

namespace ApiGateway.Services;

public class AutoMapperProfile:Profile
{

    public AutoMapperProfile()
    {
        CreateMap<ApiRoute, RouteConfig>()
            .ForMember(x=>x.RouteId, y=>y.MapFrom(x=>x.Id.ToString()))
            // .ForMember(x=>x.AuthorizationPolicy,opt => opt.MapFrom(src => src.ApiRouteConfig != null && src.ApiRouteConfig.Auth != null
            //     ? src.ApiRouteConfig.Auth
            //     : "Basic"))
            // .ForMember(x=>x.Metadata, opt=>opt.MapFrom(x=> new Dictionary<string, string>
            //     { { "Authorization", "Basic "  } }
            // ))
            .ForMember(dest => dest.Match, opt => opt.MapFrom(src => new RouteMatch
            {
                Path = src.Path,
                Methods = src.Methods,
                Headers = new List<RouteHeader>
                {
                    new RouteHeader
                    {
                        Name = "x-route-id",
                        Values = new[] { src.Id.ToString() },
                        Mode = HeaderMatchMode.ExactHeader,
                        IsCaseSensitive = false
                    }
                }
            }))
            .ForMember(dest => dest.Transforms, opt => opt.MapFrom(src => new List<Dictionary<string, string>>
            {
                new Dictionary<string, string> { { "RequestHeaderRemove", "x-route-id" } }
            }))
            .ReverseMap()
            .ForMember(dest => dest.Path, opt => opt.MapFrom(src => src.Match.Path))
            .ForMember(dest => dest.Methods, opt => opt.MapFrom(src => string.Join(",", src.Match.Methods)));

        CreateMap<ClusterConfigModel, ApiCluster>()
            .ForMember(dest => dest.ClusterDestination, opt => opt.MapFrom(src =>
                src.ClusterDestination.Select(kvp => new ClusterDestination
                {
                    Name = kvp.Name, 
                    DestinationAddress = kvp.DestinationAddress,
                }).ToList()
            ));
        CreateMap<ApiCluster, ClusterConfig>()
            .ForMember(dest => dest.ClusterId, opt => opt.MapFrom(src => src.Id.ToString()))
            .ForMember(dest => dest.Destinations, opt => opt.MapFrom(src =>
                src.ClusterDestination.ToDictionary(
                    d => d.Name,
                    d => new DestinationConfig { Address = d.DestinationAddress }
                )));


        CreateMap<ApiRoute, ApiRouteModel>()
            .ReverseMap();
        CreateMap<ApiRouteConfig, ApiRouteConfigModel>()
            .ReverseMap();
        CreateMap<ApiRouteConfig, GetApiRouteConfigModel>()
            .ReverseMap();



    } 
    
}