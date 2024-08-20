using System;
using System.Globalization;
using System.Security.Claims;
using Deli.DATA;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Serilog;
using Swashbuckle.AspNetCore.SwaggerUI;
using Deli.Extensions;
using Deli.Helpers;
using Microsoft.EntityFrameworkCore;
using ConfigurationProvider = Deli.Helpers.ConfigurationProvider;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
var builder = WebApplication.CreateBuilder(args);
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

builder.Services.AddSignalR();

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Error()
    .WriteTo.File("logs/log.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost",
        builder =>
        {
            
            builder.WithOrigins(
                "http://localhost:3000", "http://db.example.internal:3000",
                "http://localhost:3001", "http://db.example.internal:3001",
                "http://localhost:3002", "http://db.example.internal:3002", 
                "http://localhost:3003", "http://db.example.internal:3003",
                    
                "http://localhost:8080", "http://db.example.internal:8080",
                "http://localhost:8081", "http://db.example.internal:8081",
                "http://localhost:8082", "http://db.example.internal:8082", 
                "http://localhost:8083", "http://db.example.internal:8083",
                    
                "http://localhost:63342", "http://db.example.internal:63342", 
                    
                "http://localhost:6772", "http://db.example.internal:6772",
                    
                "http://localhost:2295", "http://db.example.internal:2295",
                
                "http://localhost:9388", "http://db.example.internal:9388",
                
                "http://localhost:3000", "http://db.example.internal:3000",
                "http://localhost:3001", "http://db.example.internal:3001",
                "http://localhost:3002", "http://db.example.internal:3002", 
                "http://localhost:3003", "http://db.example.internal:3003",
                    
                "http://localhost:8080", "http://db.example.internal:8080",
                "http://localhost:8081", "http://db.example.internal:8081",
                "http://localhost:8082", "http://db.example.internal:8082", 
                "http://localhost:8083", "http://db.example.internal:8083",
                    
                "http://localhost:63342", "http://db.example.internal:63342", 
                    
                "http://localhost:6772", "http://db.example.internal:6772",
                    
                "http://localhost:2295", "http://db.example.internal:2295",
                
                "http://localhost:9388", "http://db.example.internal:9388",
                "http://localhost:3387", "http://db.example.internal:9388",

                "http://delitoolsbasra.com",
                "http://dashboard.delitoolsbasra.com",

                "https://localhost:3000", "https://db.example.internal:3000",
                "https://localhost:3001", "https://db.example.internal:3001",
                "https://localhost:3002", "https://db.example.internal:3002", 
                "https://localhost:3003", "https://db.example.internal:3003",
                    
                "https://localhost:8080", "https://db.example.internal:8080",
                "https://localhost:8081", "https://db.example.internal:8081",
                "https://localhost:8082", "https://db.example.internal:8082", 
                "https://localhost:8083", "https://db.example.internal:8083",
                    
                "https://localhost:63342", "https://db.example.internal:63342", 
                    
                "https://localhost:6772", "https://db.example.internal:6772",
                    
                "https://localhost:2295", "https://db.example.internal:2295",
                
                "https://localhost:9388", "https://db.example.internal:9388",
                "https://localhost:3387", "https://db.example.internal:9388",
                
                "https://localhost:3000", "https://db.example.internal:3000",
                "https://localhost:3001", "https://db.example.internal:3001",
                "https://localhost:3002", "https://db.example.internal:3002", 
                "https://localhost:3003", "https://db.example.internal:3003",
                    
                "https://localhost:8080", "https://db.example.internal:8080",
                "https://localhost:8081", "https://db.example.internal:8081",
                "https://localhost:8082", "https://db.example.internal:8082", 
                "https://localhost:8083", "https://db.example.internal:8083",
                    
                "https://localhost:63342", "https://db.example.internal:63342", 
                    
                "https://localhost:6772", "https://db.example.internal:6772",
                    
                "https://localhost:2295", "https://db.example.internal:2295",
                
                "https://localhost:9388", "https://db.example.internal:9388",

                "https://delitoolsbasra.com",
                "https://dashboard.delitoolsbasra.com")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
    
});

builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
        options.SerializerSettings.Converters.Add(new IsoDateTimeConverter
            { DateTimeStyles = DateTimeStyles.AssumeUniversal });
    });

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => { options.OperationFilter<PascalCaseQueryParameterFilter>(); });
builder.Services.AddIdentityServices(builder.Configuration);
builder.Services.AddApplicationServices(builder.Configuration);

// Add LinkedIn authentication

builder.Services.AddAuthentication()
    .AddLinkedIn(options =>
    {
        options.ClientId = builder.Configuration["Authentication:LinkedIn:ClientId"];
        options.ClientSecret = builder.Configuration["Authentication:LinkedIn:ClientSecret"];
    });

IConfiguration configuration = builder.Configuration;
        ConfigurationProvider.Configuration = configuration;
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);


        var app = builder.Build();

        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
            options.RoutePrefix = string.Empty;
            options.DocExpansion(DocExpansion.None);
        });
        app.UseHttpsRedirection();
        app.UseStaticFiles();
app.UseCors("AllowLocalhost");
       
       // app.UseMiddleware<CustomUnauthorizedMiddleware>();
        //app.UseMiddleware<CustomPayloadTooLargeMiddleware>();
        app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.Use(async (context, next) =>
{
    if (context.User.Identity.IsAuthenticated)
    {
        var dbContext = context.RequestServices.GetRequiredService<DataContext>();
        var userId = Guid.Parse(context.User.FindFirstValue(ClaimTypes.NameIdentifier));
        var user = await dbContext.Users.AsNoTracking().Where(e => !e.Deleted && e.Id == userId).FirstOrDefaultAsync();

        if (user == null)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Unauthorized");
            return;
        }

        if (user.IsLocked)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Account is locked");
            return;
        }

        if (user.OTPrequired == true)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Please verify your OTP");
            return;
        }
    }
    await next.Invoke();
});
        

        app.UseAuthorization();
        app.UseStaticFiles();
        app.MapControllers();
        app.MapHup();
        app.MapControllers();





        app.Run();

        app.Run();
