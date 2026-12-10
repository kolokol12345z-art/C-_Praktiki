using System.Reflection;
using System.Text.Json.Serialization;
using FitnessTracker.Data;
using FitnessTracker.Filters;
using FitnessTracker.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

const string FrontendPolicyName = "Frontend";

var builder = WebApplication.CreateBuilder(args);

var provider = builder.Configuration["Database:Provider"] ?? "PostgreSQL";

builder.Services.AddDbContext<FitnessContext>(options =>
{
    if (provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
    {
        var databasePath = Path.Combine(builder.Environment.ContentRootPath, "fitness-local.db");
        var sqliteConnection = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder
        {
            DataSource = databasePath
        };
        options.UseSqlite(sqliteConnection.ToString());
    }
    else if (provider.Equals("PostgreSQL", StringComparison.OrdinalIgnoreCase))
    {
        var connectionString = builder.Configuration.GetConnectionString("FitnessDb")
            ?? throw new InvalidOperationException("ConnectionStrings:FitnessDb is not configured.");
        options.UseNpgsql(connectionString);
    }
    else
    {
        throw new InvalidOperationException($"Unknown database provider: {provider}");
    }
});
builder.Services.AddScoped<ActivityService>();

builder.Services
    .AddControllers(options => options.Filters.Add<BusinessRuleExceptionFilter>())
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendPolicyName, policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173",
                "http://localhost:4173", "http://127.0.0.1:4173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Fitness Tracker API",
        Version = "v1",
        Description = "Учет тренировочных программ, упражнений и выполненных активностей."
    });

    var xmlFileName = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlFilePath = Path.Combine(AppContext.BaseDirectory, xmlFileName);

    options.IncludeXmlComments(xmlFilePath);
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<FitnessContext>();

    // База данных и начальные данные создаются при первом запуске.
    context.Database.EnsureCreated();
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseCors(FrontendPolicyName);
app.MapControllers();

app.Run();
