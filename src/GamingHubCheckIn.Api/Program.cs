using System.Text.Json.Serialization;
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

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    await DevelopmentSeeder.SeedAsync(app.Services);
}
else
{
    app.UseHttpsRedirection();
}

app.MapControllers();

app.Run();

public partial class Program;   // nodig voor de integratietests
