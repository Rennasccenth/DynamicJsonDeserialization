using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PlaygroundWebAPI.ExternalEvents;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddExternalEvents();

builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssembly(typeof(Program).Assembly);
});

WebApplication app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

IJsonTypeInfoResolver customTypeInfoResolver = app.Services.GetRequiredService<PolymorphicExternalEventTypeResolver>();
// This tests the JSON serializing for the type

app.MapPost("/processEvent", async (context) =>
    {
        try
        {
            BaseExternalEvent? resolvedExternalEvent = await context.Request.ReadFromJsonAsync<BaseExternalEvent>(
                new JsonSerializerOptions()
                {
                    AllowOutOfOrderMetadataProperties = true,
                    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
                    TypeInfoResolver = customTypeInfoResolver
                },
                context.RequestAborted);

            if (resolvedExternalEvent is not null)
            {
                var mediator = context.RequestServices.GetRequiredService<IMediator>();
                await mediator.Publish(resolvedExternalEvent, context.RequestAborted);
            }
        }
        catch (Exception e)
        {
            ProblemDetailsContext problemDetailsContext = new()
            {
                ProblemDetails = new ProblemDetails
                {
                    Title = e.GetType().Name,
                    Detail = e.Message,
                    Status = StatusCodes.Status500InternalServerError,
                },
                HttpContext = context,
                Exception = e
            };
            await context.Response.WriteAsJsonAsync(problemDetailsContext.ProblemDetails);
        }
    })
    .WithName("ProcessSecondEvent");


app.MapControllers();

app.Run();