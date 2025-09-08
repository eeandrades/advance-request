using Asp.Versioning;
using Microsoft.OpenApi.Models;
using ReceivableAdvance.Setup;
using ReceivableAdvance.WebApi.Endpoints.ReceivableAdvanceRequests;
using System.Text.Json.Serialization;


WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.SetupReceivableAdvance();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



builder.Services
    .AddApiVersioning(options =>
    {
        options.DefaultApiVersion = new ApiVersion(1, 0);
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.ReportApiVersions = true;
    })
    .AddApiExplorer(options =>
      {
          options.GroupNameFormat = "'v'VVV"; // Format for OpenAPI document names
          options.SubstituteApiVersionInUrl = true; // Replace {version:apiVersion} in URLs
      });

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Advance Request API",
        Version = "v1"
    });

    options.CustomSchemaIds(type =>
    {
        return type.IsNested && type.DeclaringType is not null ? $"{type.DeclaringType.Name.Replace("Endpoint", ".")}{type.Name}" : type.Name;
    });
});

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

WebApplication app = builder.Build();

Asp.Versioning.Builder.ApiVersionSet versions = app.NewApiVersionSet()
    .HasApiVersion(new ApiVersion(1, 0))
    .Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapReceivableAdvanceRequestsGroup(versions);

app.Run();

