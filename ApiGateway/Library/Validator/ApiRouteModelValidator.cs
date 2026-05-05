using System.Collections.Generic;
using System.Linq;
using ApiGateway.Models;
using FluentValidation;

namespace ApiGateway.Library.Validator;

public class ApiRouteModelValidator: AbstractValidator<ApiRouteModel>
{
    private static readonly string[] AllowedAuthTypes =
    {
        "Basic",
        "Bearer",
        "HMAC"
    };
    public ApiRouteModelValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Route name is required.");
        
     
       

    }
}