using AppointmentBookingAPI.Middlewares;
using AppointmentBookingAPI.Services;
using AppointmentBookingDataAccessLayer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

//For using Serilog libary
builder.Host.UseSerilog((context, configuration) =>
{
    configuration.ReadFrom.Configuration(context.Configuration);
});

// Register JWT Token Service
builder.Services.AddScoped<JwtTokenService>();

// Read JWT configuration
string? secretKey =
    builder.Configuration["Jwt:SecretKey"];

string? issuer =
    builder.Configuration["Jwt:Issuer"];

string? audience =
    builder.Configuration["Jwt:Audience"];

if (string.IsNullOrWhiteSpace(secretKey) ||
    string.IsNullOrWhiteSpace(issuer) ||
    string.IsNullOrWhiteSpace(audience))
{
    throw new InvalidOperationException(
        "JWT configuration is missing."
    );
}

// Decode Base64 secret key
var keyBytes = System.Text.Encoding.UTF8.GetBytes(secretKey);

if (keyBytes.Length < 32)
{
    throw new InvalidOperationException(
        "JWT SecretKey must contain at least 32 bytes."
    );
}

// Configure JWT Authentication
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = issuer,
                ValidAudience = audience,

                IssuerSigningKey =
                    new SymmetricSecurityKey(keyBytes),

                RoleClaimType = ClaimTypes.Role
            };
    });


builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CustomerOnly", policy =>
        policy.RequireRole("Customer"));

    options.AddPolicy("ProviderOnly", policy =>
        policy.RequireRole("Provider"));

    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Admin"));

    options.AddPolicy("CustomerOrProvider", policy =>
        policy.RequireRole("Customer", "Provider"));
});



// Enable Authorization
builder.Services.AddAuthorization();



// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();


builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter your JWT token here."
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});




// This for CORS to check whice browser can accses my api
builder.Services.AddCors(options =>
{
    options.AddPolicy("AppointmentBookingApiCorsPolicy", policy =>
    {
        policy
            .WithOrigins(
                "https://localhost:7200",
                "http://localhost:5027"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});



// بهذا، أي Endpoint في المشروع سيحتاج إلى JWT صالح حتى يسمح بالوصول إليه.
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

AuthData.Configure(builder.Configuration);
AvailabilityData.Configure(builder.Configuration);
BookingData.Configure(builder.Configuration);
ProviderData.Configure(builder.Configuration);
ProviderServicesData.Configure(builder.Configuration);
ProviderTimeOffData.Configure(builder.Configuration);
ServiceData.Configure(builder.Configuration);
ServicesProviderData.Configure(builder.Configuration);
UserData.Configure(builder.Configuration);

var app = builder.Build();

app.UseSerilogRequestLogging(); //For using Serilog libary

app.UseMiddleware<GlobalExceptionHandlingMiddleware>(); // For GlobalExceptionHandlingMiddleware

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AppointmentBookingApiCorsPolicy");  // This for Apply CORS

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();

