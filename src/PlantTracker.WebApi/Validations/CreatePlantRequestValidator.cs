using FastEndpoints;
using FluentValidation;
using PlantTracker.WebApi.Models;

namespace PlantTracker.WebApi.Validations
{
    public class CreatePlantRequestValidator : Validator<CreatePlantRequest>
    {
        public CreatePlantRequestValidator()
        {
            RuleFor(x => x.CommonName)
                .NotEmpty()
                .WithMessage("CommonName must be valued.")
                .MinimumLength(2)
                .WithMessage("Minimum length for CommonName is 2 characters.")
                .MaximumLength(100)
                .WithMessage("Maximum length for CommonName is 100 characters.")
                .Matches("^[a-zA-Z ]+$")
                .WithMessage("CommonName must only contain letters and spaces!");

            RuleFor(x => x.ScientificName)
                .NotEmpty()
                .WithMessage("ScientificName must be valued.")
                .MinimumLength(2)
                .WithMessage("Minimum length for ScientificName is 2 characters.")
                .MaximumLength(100)
                .WithMessage("Maximum length for ScientificName is 100 characters.")
                .Matches("^[a-zA-Z ]+$")
                .WithMessage("ScientificName must only contain letters and spaces!");

            RuleFor(x => x.Age)
                .NotEmpty()
                .WithMessage("Age must be valued.")
                .GreaterThan(0)
                .WithMessage("Age must be greater than 0.");

            RuleFor(x => x.Duration)
                .NotEmpty()
                .WithMessage("Duration must be valued.")
                .IsInEnum()
                .WithMessage("Duration must be a valid value from the Duration enum.");

            RuleFor(x => x.Url)
                .NotEmpty()
                .WithMessage("URL must be valued.")
                .MaximumLength(2048)
                .WithMessage("URL must not exceed 2048 characters.")
                .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _))
                .WithMessage("URL must be a valid absolute URL.");
        }
    }
}