using ShipmentManagementApi.Services;
using ShipmentManagementApi.Interfaces;
using ShipmentManagementApi.Models;
using ShipmentManagementApi.Configuration;
using FluentValidation;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
LoggingConfiguration.ConfigureSerilog();
builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddControllers()
    .AddNewtonsoftJson();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure OAuth settings
builder.Services.Configure<OAuthSettings>(
    builder.Configuration.GetSection("OAuth"));

// Configure Hillebrand Gori API settings
builder.Services.Configure<HillebrandGoriApiSettings>(
    builder.Configuration.GetSection("HillebrandGoriApi"));

// Configure HTTP client for Hillebrand Gori API
builder.Services.AddHttpClient<IHillebrandGoriService, HillebrandGoriService>(client =>
{
    client.DefaultRequestHeaders.Add("User-Agent", "ShipmentManagementApi/1.0");
});

// Register services
builder.Services.AddScoped<IHillebrandGoriService, HillebrandGoriService>();
builder.Services.AddSingleton<IOAuthService, OAuthService>();

// Add validators
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngularApp");

// Add request/response logging middleware
app.AddRequestResponseLogging();

app.UseAuthorization();
app.MapControllers();

// Handle application lifecycle with logging
LoggingConfiguration.LogApplicationLifecycle(() => app.Run());
