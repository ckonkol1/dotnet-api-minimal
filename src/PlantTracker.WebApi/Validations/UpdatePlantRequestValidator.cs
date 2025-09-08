using FastEndpoints;
using FluentValidation;
using PlantTracker.WebApi.Models;

namespace PlantTracker.WebApi.Validations
{
    public class UpdatePlantRequestValidator : Validator<UpdatePlantRequest>
    {
        public UpdatePlantRequestValidator()
        {
            RuleFor(x => x.CommonName)
                .MinimumLength(2)
                .WithMessage("Minimum length for CommonName is 2 characters.")
                .MaximumLength(100)
                .WithMessage("Maximum length for CommonName is 100 characters.")
                .Matches("^[a-zA-Z ]+$")
                .WithMessage("CommonName must only contain letters and spaces!")
                .When(x => !string.IsNullOrEmpty(x.CommonName));

            RuleFor(x => x.ScientificName)
                .MinimumLength(2)
                .WithMessage("Minimum length for ScientificName is 2 characters.")
                .MaximumLength(100)
                .WithMessage("Maximum length for ScientificName is 100 characters.")
                .Matches("^[a-zA-Z ]+$")
                .WithMessage("ScientificName must only contain letters and spaces!")
                .When(x => !string.IsNullOrEmpty(x.ScientificName));

            RuleFor(x => x.Age)
                .GreaterThan(0)
                .WithMessage("Age must be greater than 0.")
                .When(x => x.Age.HasValue);


            RuleFor(x => x.Duration)
                .IsInEnum()
                .WithMessage("Duration must be a valid value from the Duration enum.")
                .When(x => x.Duration.HasValue);

            RuleFor(x => x.Url)
                .MaximumLength(2048)
                .WithMessage("URL must not exceed 2048 characters.")
                .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _))
                .WithMessage("URL must be a valid absolute URL.")
                .When(x => !string.IsNullOrEmpty(x.Url));
        }
    }
}