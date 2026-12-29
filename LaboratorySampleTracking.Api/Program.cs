using LaboratorySampleTracking.Api.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using LaboratorySampleTracking.Api.Repositories;
using LaboratorySampleTracking.Api.Services;
using FluentValidation;
using LaboratorySampleTracking.Api.Validators;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using LaboratorySampleTracking.Api.Middleware;
using Serilog;
using LaboratorySampleTracking.Api.Hubs;
using LaboratorySampleTracking.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((context, configuration) =>
    configuration.WriteTo.Console());

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSignalR();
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
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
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
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(EfGenericRepository<>));
builder.Services.AddScoped<IAnalysisRequestService, AnalysisRequestService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAnalysisUpdateService, AnalysisUpdateService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!context.Users.Any(user => user.Role == "LabExpert"))
    {
        var expert = new LaboratorySampleTracking.Api.Models.AppUser
        {
            FullName = "Laboratory Expert",
            Email = "expert@lab.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Expert123!"),
            Role = "LabExpert"
        };

        context.Users.Add(expert);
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

app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();
app.MapControllers();
app.MapHub<AnalysisHub>("/hubs/analysis");

app.Run();