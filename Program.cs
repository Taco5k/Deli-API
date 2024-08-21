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

// Setting up QuestPDF license
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

// Logging configuration
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Error()
    .WriteTo.File("logs/log.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

// Service configurations
builder.Services.AddRouting(options => options.LowercaseUrls = true);
//builder.Services.AddSignalR();

// Configure CORS to restrict origins
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost",
        builder =>
        {
            builder
                .WithOrigins("http://testingcors.com")
                .AllowCredentials()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
        options.SerializerSettings.Converters.Add(new IsoDateTimeConverter
        {
            DateTimeStyles = DateTimeStyles.AssumeUniversal
        });
    });

// Swagger configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => 
{
    options.OperationFilter<PascalCaseQueryParameterFilter>();
});

// Identity and application services configuration
builder.Services.AddIdentityServices(builder.Configuration);
builder.Services.AddApplicationServices(builder.Configuration);

// LinkedIn authentication configuration
builder.Services.AddAuthentication()
    .AddLinkedIn(options =>
    {
        options.ClientId = builder.Configuration["Authentication:LinkedIn:ClientId"];
        options.ClientSecret = builder.Configuration["Authentication:LinkedIn:ClientSecret"];
    });

// Set the configuration globally
ConfigurationProvider.Configuration = builder.Configuration;
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var app = builder.Build();

// Swagger setup
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
    options.RoutePrefix = string.Empty;
    options.DocExpansion(DocExpansion.None);
});

app.UseHttpsRedirection();
app.UseStaticFiles();

// Apply CORS before routing
app.UseCors("AllowLocalhost");

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Custom middleware for user validation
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

        if (user.OTPrequired)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Please verify your OTP");
            return;
        }
    }
    await next.Invoke();
});

app.MapControllers();
//app.MapHubs(); // Assuming you have SignalR hubs configured

app.Run();
