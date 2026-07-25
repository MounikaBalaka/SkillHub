using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using SkillHub.API.Data;
using SkillHub.API.Middleware;
using SkillHub.API.Repository;
using SkillHub.API.Service;
using Swashbuckle.AspNetCore.SwaggerGen;
using Serilog;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Serilog configuration
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug() // Minimum log level
    .WriteTo.Console() // Console logs
    .WriteTo.File("C://Projects//Logs//app-log-.txt", // File logs (daily)
    rollingInterval: RollingInterval.Day, 
    retainedFileCountLimit: 7, // keep logs for 7 days
    shared: true)
    .CreateLogger();
// Replace default .NET logger with Serilog
builder.Host.UseSerilog();
// Cross Origion resource sharing (Browser compatability)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod();
    });
});
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// By default it will be Scoped service 
builder.Services.AddDbContext<SkillHubDbContext>(options =>
{ 
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<ISkillRepository, SkillService>();
builder.Services.AddScoped<IUserRepository, UserService>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeService>();

// JWT configuration
var jwtSection = builder.Configuration.GetSection("JwtSettings");
var key = jwtSection.GetValue<string>("securitykey") ?? throw new InvalidOperationException("JWT Key not configured");
var issuer = jwtSection.GetValue<string>("Issuer");
var audience = jwtSection.GetValue<string>("Audience");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = !string.IsNullOrWhiteSpace(issuer),
        ValidIssuer = issuer,
        ValidateAudience = !string.IsNullOrWhiteSpace(audience),
        ValidAudience = audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
        ValidateLifetime = true
    };
});

// Token service to create tokens
builder.Services.AddScoped<SkillHub.API.Service.ITokenService, SkillHub.API.Service.TokenService>();

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = ApiVersionReader.Combine(
        new QueryStringApiVersionReader("api-version"),
        new HeaderApiVersionReader("X-Version"),
        new UrlSegmentApiVersionReader()
        );
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();

// Ensure authentication/authorization middleware are in correct order
app.UseAuthentication();
app.UseAuthorization();

// Global exception handler middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseCors("AllowAngular");

app.MapControllers(); // Enables Attribute Routing for Controllers  

app.Run();