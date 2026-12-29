
using System.Text;
using FluentValidation;
using LaboratorySampleTracking.Api.Data;
using LaboratorySampleTracking.Api.Hubs;
using LaboratorySampleTracking.Api.Middleware;
using LaboratorySampleTracking.Api.Models;
using LaboratorySampleTracking.Api.Repositories;
using LaboratorySampleTracking.Api.Services;
using LaboratorySampleTracking.Api.Validators;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
    configuration.WriteTo.Console());

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSignalR();

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT Key is missing.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey))
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;

                if (!string.IsNullOrEmpty(accessToken) &&
                    path.StartsWithSegments("/hubs/analysis"))
                {
                    context.Token = accessToken;
                }

                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddValidatorsFromAssemblyContaining<CreateAnalysisRequestValidator>();

builder.Services.AddScoped(
    typeof(IGenericRepository<>),
    typeof(EfGenericRepository<>));

builder.Services.AddScoped<IAnalysisRequestService, AnalysisRequestService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAnalysisUpdateService, AnalysisUpdateService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    context.Database.Migrate();

    if (app.Environment.IsDevelopment())
    {
        var expert = context.Users.FirstOrDefault(
            user => user.Email == "expert@lab.com");

        if (expert == null)
        {
            expert = new AppUser();
            context.Users.Add(expert);
        }

        expert.FullName = "Laboratory Expert";
        expert.Email = "expert@lab.com";
        expert.PasswordHash = BCrypt.Net.BCrypt.HashPassword("Expert123!");
        expert.Role = "LabExpert";

        var company = context.Users.FirstOrDefault(
            user => user.Email == "company@test.com");

        if (company == null)
        {
            company = new AppUser();
            context.Users.Add(company);
        }

        company.FullName = "Test Company";
        company.Email = "company@test.com";
        company.PasswordHash = BCrypt.Net.BCrypt.HashPassword("Company123!");
        company.Role = "Company";

        context.SaveChanges();
    }
}

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseMiddleware<RequestTimingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<AnalysisHub>("/hubs/analysis");

app.Run();
