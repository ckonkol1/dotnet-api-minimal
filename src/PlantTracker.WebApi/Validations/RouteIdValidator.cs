using System.Text.RegularExpressions;

namespace PlantTracker.WebApi.Validations;

public class RouteIdValidator(RequestDelegate next)
{
    private static readonly Regex PlantRoutePattern = new(@"^/v1/plant/([^/\?]+)/?$", RegexOptions.IgnoreCase);

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value;
        var match = PlantRoutePattern.Match(path ?? "");

        if (match.Success)
        {
            var idValue = match.Groups[1].Value;

            if (!Guid.TryParse(idValue, out var guid))
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsJsonAsync(new
                {
                    Message = "Invalid plant ID format. Expected a valid GUID.",
                    ProvidedValue = idValue,
                    ExpectedFormat = "GUID (e.g., 123e4567-e89b-12d3-a456-426614174000)"
                });
                return;
            }

            if (guid == Guid.Empty)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsJsonAsync(new
                {
                    Message = "Plant ID cannot be an empty GUID",
                    ProvidedValue = idValue
                });
                return;
            }
        }

        await next(context);
    }
}