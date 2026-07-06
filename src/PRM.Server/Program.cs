using System.Text;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using PRM.Application;
using PRM.Infrastructure;
using PRM.Server.Authentication;
using PRM.Server.Bootstrap;
using PRM.Server.Documentation;
using PRM.Server.Endpoints;
using PRM.Server.Scheduler;

const string ConnectionStringName = "Default";

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString(ConnectionStringName)
    ?? throw new InvalidOperationException(
        $"Connection string '{ConnectionStringName}' is missing in appsettings.json.");

builder.Services.AddInfrastructure(connectionString, builder.Configuration);
builder.Services.AddApplication();

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName));
builder.Services.AddSingleton<JwtTokenGenerator>();

var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
    ?? throw new InvalidOperationException("Missing 'Jwt' configuration section.");
if (string.IsNullOrWhiteSpace(jwtSettings.SigningKey))
    throw new InvalidOperationException("Jwt:SigningKey must be configured.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SigningKey)),
            ClockSkew = TimeSpan.FromMinutes(1),
        };
    });

builder.Services.AddAuthorization();

builder.Services.Configure<SchedulerSettings>(builder.Configuration.GetSection(SchedulerSettings.SectionName));
builder.Services.AddHostedService<SchedulerHostedService>();

builder.Services.AddPrmSwagger();

var app = builder.Build();

if (args.Any(a => string.Equals(a.TrimStart('-'), SeedCommand.Name, StringComparison.OrdinalIgnoreCase)))
{
    await SeedCommand.RunAsync(app.Services);
    return;
}

if (args.Any(a => string.Equals(a.TrimStart('-'), ResetSchemaCommand.Name, StringComparison.OrdinalIgnoreCase)))
{
    await ResetSchemaCommand.RunAsync(app.Services);
    return;
}

await DatabaseInitializer.EnsureSchemaAsync(app.Services);

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();
app.MapUserEndpoints();
app.MapEmployeeEndpoints();
app.MapEmployeeSkillEndpoints();
app.MapProjectEndpoints();
app.MapMilestoneEndpoints();
app.MapAllocationEndpoints();
app.MapTimesheetEndpoints();
app.MapActivityTagEndpoints();
app.MapSystemConfigEndpoints();
app.MapAiEndpoints();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

await app.RunAsync();
