using System.Text.Json.Serialization;
using GamingHubCheckIn.Api.Demo;
using GamingHubCheckIn.AppLogic;
using GamingHubCheckIn.Infrastructure;
using GamingHubCheckIn.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// --- Framework ---
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

// --- Lagen ---
builder.Services.AddAppLogic();
builder.Services.AddInfrastructure(builder.Configuration);
var isDemo = builder.AddDemo();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

// De gebouwde frontend, als die in wwwroot staat (zie Dockerfile)
app.UseStaticFiles();

if (isDemo)
{
    app.UseDemo();
}
else if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    await DevelopmentSeeder.SeedAsync(app.Services);
}
else
{
    app.UseHttpsRedirection();
}

app.MapControllers();
app.Map("/api/{**path}", () => Results.NotFound());
app.MapFallbackToFile("index.html");

app.Run();

public partial class Program;   // nodig voor de integratietests
