using HackerRank1.Common.Security;
using HackerRank1.Features.Auth.Login;
using HackerRank1.Features.Books.GetByLibrary;
using HackerRank1.Features.Libraries.Create;
using HackerRank1.Features.Libraries.GetAll;
using HackerRank1.Features.Libraries.GetById;
using HackerRank1.Features.Libraries.Update;
using LibraryService.WebAPI.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

namespace LibraryService.WebAPI;

public sealed class Startup
{
    public Startup(IConfiguration configuration) => Configuration = configuration;
    public IConfiguration Configuration { get; }

    public void ConfigureServices(IServiceCollection services)
    {
        var jwtSettings = Configuration.GetSection("JwtSettings").Get<JwtSettings>()
            ?? throw new InvalidOperationException("Invalid JWT Settings");
        services.AddSingleton(jwtSettings);

        services.AddScoped<LoginHandler>();
        services.AddScoped<GetAllLibrariesHandler>();
        services.AddScoped<GetLibraryByIdHandler>();
        services.AddScoped<CreateLibraryHandler>();
        services.AddScoped<UpdateLibraryHandler>();
        services.AddScoped<GetBooksByLibraryHandler>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidateAudience = true,
                ValidAudience = jwtSettings.Audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
        });
        services.AddAuthorization();
        services.AddCors(options => options.AddPolicy("Frontend", policy => policy
            .WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));
        services.AddDbContextPool<LibraryContext>(options =>
            options.UseNpgsql(Configuration.GetConnectionString("DefaultConnection"), postgres =>
                postgres.EnableRetryOnFailure(1, TimeSpan.FromSeconds(5), null)), poolSize: 20);
        services.AddControllers();
        services.AddSwaggerGen(options => options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "LibraryService API",
            Version = "v1",
            Description = "A simple example ASP.NET Core Web API for LibraryService"
        }));
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseSwagger();
            app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "LibraryService API v1"));
        }
        using (var scope = app.ApplicationServices.CreateScope())
        {
            scope.ServiceProvider.GetRequiredService<LibraryContext>().Database.Migrate();
        }
        app.UseRouting();
        app.UseCors("Frontend");
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseEndpoints(endpoints => endpoints.MapControllers());
    }
}