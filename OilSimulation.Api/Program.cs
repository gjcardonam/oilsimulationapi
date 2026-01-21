using System.Text.Json.Serialization;
using FluentValidation;
using OilSimulation.Application.Validation;
using OilSimulation.Application.Simulation;
using OilSimulation.Domain.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddValidatorsFromAssemblyContaining<SimulationRequestValidator>();
builder.Services.AddScoped<IValidationService, SimulationValidationService>();
builder.Services.AddScoped<IPipeNetworkBuilder, PipeNetworkBuilder>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "OilSimulation API v1");
    });
}

app.UseHttpsRedirection();

app.MapPost("/api/simulations/validate",
    async (SimulationRequest request, IValidationService validationService, CancellationToken cancellationToken) =>
    {
        var result = await validationService.ValidateAsync(request, cancellationToken);
        return result.IsValid ? Results.Ok(result) : Results.BadRequest(result);
    })
    .WithName("ValidateSimulationPayload");

app.MapPost("/api/simulations/inspect-network",
    (SimulationRequest request, IPipeNetworkBuilder networkBuilder) =>
    {
        var network = networkBuilder.Build(request);
        return Results.Ok(network);
    })
    .WithName("InspectSimulationNetwork");

app.Run();
