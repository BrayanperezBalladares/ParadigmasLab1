using LibraryService.Api.Auth;
using LibraryService.BusinessLogic.Interfaces;
using LibraryService.BusinessLogic.Services;
using LibraryService.DataAccess.Data;
using LibraryService.DataAccess.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
namespace LibraryService.Api;

public class Startup
{
    public Startup(IConfiguration c) => Configuration = c; public IConfiguration Configuration { get; }
    public void ConfigureServices(IServiceCollection s) { var jwt = Configuration.GetSection("JwtSettings").Get<JwtSettings>() ?? throw new InvalidOperationException("Invalid JWT Settings"); s.AddSingleton(jwt); s.AddScoped<IAuthenticationService, AuthenticationService>(); s.AddScoped<ILibraryRepository, LibraryRepository>(); s.AddScoped<IBookRepository, BookRepository>(); s.AddScoped<ILibrariesService, LibrariesService>(); s.AddScoped<IBooksService, BooksService>(); s.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters { ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)), ValidateIssuer = true, ValidIssuer = jwt.Issuer, ValidateAudience = true, ValidAudience = jwt.Audience, ValidateLifetime = true, ClockSkew = TimeSpan.Zero }); s.AddAuthorization(); s.AddCors(o => o.AddPolicy("Frontend", p => p.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod())); s.AddDbContextPool<LibraryContext>(o => o.UseNpgsql(Configuration.GetConnectionString("DefaultConnection"), n => { n.MigrationsAssembly("LibraryService.DataAccess"); n.EnableRetryOnFailure(1, TimeSpan.FromSeconds(5), null); }), 20); s.AddControllers(); s.AddSwaggerGen(c => c.SwaggerDoc("v1", new OpenApiInfo { Title = "LibraryService API", Version = "v1", Description = "A simple example ASP.NET Core Web API for LibraryService" })); }
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env) { if (env.IsDevelopment()) { app.UseDeveloperExceptionPage(); app.UseSwagger(); app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "LibraryService API v1")); } app.UseRouting(); app.UseCors("Frontend"); app.UseAuthentication(); app.UseAuthorization(); app.UseEndpoints(e => e.MapControllers()); }
}