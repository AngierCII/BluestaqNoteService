using Asp.Versioning;
// using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;
// using Microsoft.Identity.Web;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NoteService.Api.ApiModels;
using NoteService.Api.Data;
using NoteService.Api.OpenApi;
using NoteService.Api.Services;
using NoteService.Api.Validation;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options => options.Filters.AddService<FluentValidationFilter>());
builder.Services.AddScoped<FluentValidationFilter>();
// Enable after registering an Entra ID application and setting the AzureAd configuration.
// builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//     .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));
// builder.Services.AddAuthorization();
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = false;
    options.ReportApiVersions = true;
    options.ApiVersionReader = new UrlSegmentApiVersionReader();
}).AddMvc().AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});
builder.Services.AddOpenApi(options => options.AddSchemaTransformer<NoteOpenApiSchemaTransformer>());
builder.Services.AddHttpContextAccessor();
builder.Services.AddDbContext<NoteDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Notes") ?? "Data Source=notes.db"));
builder.Services.AddHealthChecks()
    .AddDbContextCheck<NoteDbContext>("database", tags: ["ready"]);
builder.Services.AddScoped<INoteRepository, NoteRepository>();
builder.Services.AddScoped<INoteService, NotesService>();
builder.Services.AddScoped<IValidator<NoteRequest>, NoteRequestValidator>();
builder.Services.AddScoped<IValidator<NotePatchRequest>, NotePatchRequestValidator>();
builder.Services.AddProblemDetails();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await NoteDbSeeder.SeedAsync(scope.ServiceProvider.GetRequiredService<NoteDbContext>());
}

app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    var exception = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
    var isInvalidCode = exception is InvalidLookupCodeException;
    context.Response.StatusCode = isInvalidCode ? StatusCodes.Status400BadRequest : StatusCodes.Status500InternalServerError;
    context.Response.ContentType = "application/problem+json";
    var problem = new ProblemDetails
    {
        Status = context.Response.StatusCode,
        Title = isInvalidCode ? "Invalid lookup code" : "An unexpected error occurred.",
        Detail = isInvalidCode ? exception!.Message : "The request could not be completed.",
        Instance = context.Request.Path
    };
    await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", cancellationToken: context.RequestAborted);
}));

// app.UseAuthentication();
// app.UseAuthorization();
app.UseHttpsRedirection();
app.MapControllers();
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") });

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.MapGet("/", () => Results.Redirect("/scalar/v1"));
}
else
{
    app.MapGet("/", () => Results.Ok(new { service = "NoteService", status = "running" }));
}

app.Run();

public partial class Program
{
}
