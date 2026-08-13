using System.Text;
using HackerRank1.Api.Entities;
using HackerRank1.Api.Services;
using HackerRank1.Application;
using HackerRank1.Infrastructure;
using HackerRank1.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
namespace HackerRank1.Api;

public class Startup(IConfiguration configuration)
{
    public IConfiguration Configuration { get; } = configuration; public void ConfigureServices(IServiceCollection services)
    {
        var jwt = Configuration.GetSection("JwtSettings").Get<JwtSettings>() ?? throw new InvalidOperationException("Invalid JWT Settings");
        if (string.IsNullOrWhiteSpace(jwt.SecretKey)) throw new InvalidOperationException("JwtSettings:SecretKey must be supplied externally."); services.AddSingleton(jwt).AddScoped<IAuthenticationService, AuthenticationService>(); services.AddApplication(); services.AddInfrastructure(Configuration); services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters { ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)), ValidateIssuer = true, ValidIssuer = jwt.Issuer, ValidateAudience = true, ValidAudience = jwt.Audience, ValidateLifetime = true, ClockSkew = TimeSpan.Zero }); services.AddAuthorization(); services.AddCors(o => o.AddPolicy("Frontend", p => p.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod())); services.AddControllers(); services.AddSwaggerGen(c => c.SwaggerDoc("v1", new OpenApiInfo { Title = "LibraryService API", Version = "v1", Description = "A simple example ASP.NET Core Web API for LibraryService" }));
    }
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env) { if (env.IsDevelopment()) { app.UseDeveloperExceptionPage(); app.UseSwagger(); app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "LibraryService API v1")); } if (!env.IsEnvironment("Testing")) { using var scope = app.ApplicationServices.CreateScope(); scope.ServiceProvider.GetRequiredService<LibraryContext>().Database.Migrate(); } app.UseRouting(); app.UseCors("Frontend"); app.UseAuthentication(); app.UseAuthorization(); app.UseEndpoints(e => e.MapControllers()); }
}