using Keycloak.ASPNet.Angular.Api.Startup;
using Microsoft.EntityFrameworkCore;
using Keycloak.ASPNet.Angular.Api.CodeFirstModel;
using Keycloak.ASPNet.Angular.Api.Interfaces;
using Keycloak.ASPNet.Angular.Api.Helpers;
using Keycloak.ASPNet.Angular.Api.Extensions;
using Keycloak.ASPNet.Angular.Api.UnitofWork;

namespace Keycloak.ASPNet.Angular.Api;

/// <summary>
/// Main entry-class for this application.
/// </summary>
public class Program
{
    /// <summary>
    /// Main entry-point for this application.
    /// </summary>
    /// <param name="args">An array of command-line argument strings.</param>
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container
        //builder.Services.AddScoped<ICityInterfaces, CityRepository>();
        //builder.Services.AddScoped<IZoneInterfaces, ZoneRepository>();
        //builder.Services.AddScoped<IRequestTypeCityInterfaces, RequestTypeCityServices>();
       
        builder.Services.AddApplicationServices();
        builder.Services.AddRestApi();
        builder.Services.AddOpenApi(builder.Configuration);
        builder.Services.AddAuthentication(builder.Configuration);
        builder.Services.AddAutoMapper(typeof(MappingProfiles));
        builder.Services.AddControllers();
        builder.Services.AddSwaggerGen();

        //// #region Configure CORS
        //builder.Services.AddCors(options =>
        //    options.AddPolicy("ABQAIQ", x =>
        //        x.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));
        //// #endregion

        // #region Configure CORS
        builder.Services.AddCors(options =>
            options.AddPolicy("ABQAIQ", x =>
                x.WithOrigins("https://preprodadmin.smartsortsupport.com", "https://boadmin.smartsortsupport.com", "http://localhost:4200")
                 .AllowAnyHeader()
                 .AllowAnyMethod()));
        // #endregion

        // #region Configure Database
        var ConnectionString = builder.Configuration.GetConnectionString("ABQAIQDB");
        builder.Services.AddDbContext<ApplicationDBContext>(options =>
            options.UseSqlServer(ConnectionString));
        // #endregion

        var app = builder.Build();

        // Middleware pipeline
        app.AddRestApi();
        app.AddOpenApi();
        app.AddAuthentication();

        // #region Use CORS
        app.UseCors("ABQAIQ");
        // #endregion

        app.Run();
    }
}
