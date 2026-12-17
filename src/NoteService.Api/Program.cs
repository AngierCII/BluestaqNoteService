using Microsoft.EntityFrameworkCore;
using NoteService.Api.Data;
using NoteService.Api.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDbContext<NoteDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Notes") ?? "Data Source=notes.db"));
builder.Services.AddScoped<INoteRepository, NoteRepository>();
builder.Services.AddScoped<INoteService, NotesService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await NoteDbSeeder.SeedAsync(scope.ServiceProvider.GetRequiredService<NoteDbContext>());
}

app.UseHttpsRedirection();
app.MapControllers();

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
