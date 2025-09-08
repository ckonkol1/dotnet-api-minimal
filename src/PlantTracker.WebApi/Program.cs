using Asp.Versioning;
using FastEndpoints;
using FastEndpoints.AspVersioning;
using FastEndpoints.Swagger;
using Microsoft.EntityFrameworkCore;
using PlantTracker.WebApi.Interfaces;
using PlantTracker.WebApi.Repository;
using PlantTracker.WebApi.Validations;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddDbContext<PlantRepository>(opt => opt.UseInMemoryDatabase("Plant"))
    .AddDatabaseDeveloperPageExceptionFilter()
    .AddTransient<IPlantRepository, PlantRepository>();

builder.Services.AddFastEndpoints()
    .AddVersioning(o =>
    {
        o.DefaultApiVersion = new ApiVersion(1, 0);
        o.ApiVersionReader = ApiVersionReader.Combine(
            new UrlSegmentApiVersionReader()
        );
    })
    .SwaggerDocument(o =>
    {
        o.MaxEndpointVersion = 1;
        o.DocumentSettings = s =>
        {
            s.Title = "PlantTracker.WebApi";
            s.Version = "v1";
            s.Description = "API for managing plants";
        };

        o.ShortSchemaNames = true;
    });

var app = builder.Build();

app.UseMiddleware<RouteIdValidator>();
app.UseDefaultExceptionHandler();
app.UseFastEndpoints(c =>
{
    c.Versioning.Prefix = "v"; // This will create routes like /v1/plant
    c.Versioning.PrependToRoute = true;
});
app.UseSwaggerGen();
app.Run();