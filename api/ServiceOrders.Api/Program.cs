using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using ServiceOrders.Application.Services;
using ServiceOrders.Domain.Entities;
using ServiceOrders.Application.Interfaces.DbContext;
using ServiceOrders.Application.Interfaces.Repositories;
using ServiceOrders.Infrastructure.Common;
using ServiceOrders.Infrastructure.Data;
using ServiceOrders.Infrastructure.Repositories;
using System.Text;
using ServiceOrders.Application.Interfaces.Auth;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Services, repositories and DbContext configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
    throw new InvalidOperationException("The connection string is not configured correctly.");

var dbProvider = builder.Configuration["DatabaseProvider"];
if (string.IsNullOrEmpty(dbProvider))
    throw new InvalidOperationException("The database provider is not configured correctly.");

builder.Services.AddScoped<IDbConnectionFactory>(sp =>
    new DbConnectionFactory(connectionString, dbProvider));

// Helpers
builder.Services.AddScoped<PaginationHelper>();

// Repositories
builder.Services.AddScoped<IRepository<Client>, ClientRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Application services
builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<IAuthService, AuthService>();

var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrEmpty(jwtKey))
    throw new InvalidOperationException("The JWT key is not configured correctly.");

// Authentication JWT
var key = Encoding.UTF8.GetBytes(jwtKey);
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
