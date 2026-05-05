using System.Linq;
using ApiGateway.Models;
using FluentValidation;

namespace ApiGateway.Library.Validator;

public class ClusterConfigModelValidator : AbstractValidator<ClusterConfigModel>
{
    public ClusterConfigModelValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Cluster name is required.");

        RuleFor(x => x.ClusterDestination)
            .NotNull().WithMessage("Destination list is required.")
            .Must(list => list.Any())
            .WithMessage("At least one destination is required.");

        RuleForEach(x => x.ClusterDestination)
            .SetValidator(new ClusterDestinationConfigModelValidator());
    }
}


public class ClusterDestinationConfigModelValidator : AbstractValidator<ClusterDestinationConfigModel>
{
    public ClusterDestinationConfigModelValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Destination name is required.");

        RuleFor(x => x.DestinationAddress)
            .NotEmpty().WithMessage("Destination address is required.");
    }
}