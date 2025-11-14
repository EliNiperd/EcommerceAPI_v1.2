// ✅ EcommerceAPI/Program.cs
using EcommerceAPI.Infrastructure;
using EcommerceAPI.Application.Services;
using EcommerceAPI.Domain.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Servicios
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

// Agregar Infrastructure (DbContext + Repositories)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddInfrastructure(connectionString);

// Agregar Application Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAuditService, AuditService>();

// Agregar HttpContextAccessor (necesario para AuditService)
builder.Services.AddHttpContextAccessor();

// JWT
var jwtKey = builder.Configuration["Jwt:SecretKey"];
if (!string.IsNullOrEmpty(jwtKey))
{
    var key = Encoding.ASCII.GetBytes(jwtKey);
    builder.Services.AddAuthentication()
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false
            };
        });
}

// Logging
builder.Services.AddLogging();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
