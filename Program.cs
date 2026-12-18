#define USE_PROD_DB_OFF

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
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using ConfigurationProvider = Deli.Helpers.ConfigurationProvider;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
var builder = WebApplication.CreateBuilder(args);

if (string.IsNullOrWhiteSpace(builder.Configuration["TokenKey"]))
    throw new InvalidOperationException("TokenKey is not configured. Set it as an environment variable (see .env.example).");

// Setting up QuestPDF license
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

// Logging configuration
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Error()
    .WriteTo.File("logs/log.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

// Service configurations
// #if USE_PROD_DB
// builder.Services.AddDbContext<DataContext>(
// 	options => options.UseNpgsql(Environment.GetEnvironmentVariable("DB_DELI_URL")));
// #else
// builder.Services.AddDbContext<DataContext>(
// 	options => options.UseNpgsql(builder.Configuration.GetConnectionString("server")));
// #endif
builder.Services.AddDbContext<DataContext>(
	options => options.UseNpgsql(builder.Configuration.GetConnectionString("server")));

builder.Services.AddRouting(options => options.LowercaseUrls = true);
//builder.Services.AddSignalR();

// Configure CORS to restrict origins
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost",
        builder =>
        {
            builder.WithOrigins( 
                //Http
					//Domain
                "https://dev-panel-deli.digital-logic-gen.com",
                "https://dev-deli.digital-logic-gen.com",
                		"http://delitoolsbasra.com",
                		"http://dashboard.delitoolsbasra.com",
					//Prod
                		"http://localhost:3000", "http://db.example.internal:3000",
                		"http://localhost:3001", "http://db.example.internal:3001",
                		"http://localhost:3002", "http://db.example.internal:3002", 
                		"http://localhost:3003", "http://db.example.internal:3003",
                		    
                		"http://localhost:8080", "http://db.example.internal:8080",
                		"http://localhost:8081", "http://db.example.internal:8081",
                		"http://localhost:8082", "http://db.example.internal:8082", 
                		"http://localhost:8083", "http://db.example.internal:8083",
					//Dev
                		"http://localhost:3000", "http://db.example.internal:3000",
                		"http://localhost:3001", "http://db.example.internal:3001",
                		"http://localhost:3002", "http://db.example.internal:3002", 
                		"http://localhost:3003", "http://db.example.internal:3003",
                		    
                		"http://localhost:8080", "http://db.example.internal:8080",
                		"http://localhost:8081", "http://db.example.internal:8081",
                		"http://localhost:8082", "http://db.example.internal:8082", 
                		"http://localhost:8083", "http://db.example.internal:8083",
					//Special
                		"http://localhost:63342", "http://db.example.internal:63342", 
                		"http://localhost:6772", "http://db.example.internal:6772",
                		"http://localhost:2295", "http://db.example.internal:2295",
                		"http://localhost:9388", "http://db.example.internal:9388",
                
                //Https
					//Domain
                		"https://delitoolsbasra.com",
                		"https://dashboard.delitoolsbasra.com",
					//Prod
                		"https://localhost:3000", "https://db.example.internal:3000",
                		"https://localhost:3001", "https://db.example.internal:3001",
                		"https://localhost:3002", "https://db.example.internal:3002", 
                		"https://localhost:3003", "https://db.example.internal:3003",
                		    
                		"https://localhost:8080", "https://db.example.internal:8080",
                		"https://localhost:8081", "https://db.example.internal:8081",
                		"https://localhost:8082", "https://db.example.internal:8082", 
                		"https://localhost:8083", "https://db.example.internal:8083",
					//Dev	
                		"https://localhost:3000", "https://db.example.internal:3000",
                		"https://localhost:3001", "https://db.example.internal:3001",
                		"https://localhost:3002", "https://db.example.internal:3002", 
                		"https://localhost:3003", "https://db.example.internal:3003",
                		    
                		"https://localhost:8080", "https://db.example.internal:8080",
                		"https://localhost:8081", "https://db.example.internal:8081",
                		"https://localhost:8082", "https://db.example.internal:8082", 
                		"https://localhost:8083", "https://db.example.internal:8083",
					//Special
                		"https://localhost:63342", "https://db.example.internal:63342", 
                		    
                		"https://localhost:6772", "https://db.example.internal:6772",
                		    
                		"https://localhost:2295", "https://db.example.internal:2295",
                		
                		"https://localhost:9388", "https://db.example.internal:9388"
				) 
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
});

builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        
    });

// Swagger configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => 
{
    options.OperationFilter<PascalCaseQueryParameterFilter>();
});
builder.Services.Configure<FormOptions>(options =>
{
	options.MultipartBodyLengthLimit = 100 * 1024 * 1024; // 100 MB
});


// Identity and application services configuration
builder.Services.AddIdentityServices(builder.Configuration);
builder.Services.AddApplicationServices(builder.Configuration);



// Set the configuration globally
ConfigurationProvider.Configuration = builder.Configuration;
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var app = builder.Build();

// Swagger setup
app.UseMiddleware<BasicAuthMiddleware>(builder.Configuration);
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

app.UseRouting();

app.UseCors("AllowLocalhost");

app.UseAuthentication();
app.UseAuthorization();
app.Use(async (context, next) =>
{
	context.Features.Get<IHttpMaxRequestBodySizeFeature>().MaxRequestBodySize = 100 * 1024 * 1024; // 100 MB
	await next.Invoke();
});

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
await ApplicationInitializer.InitializeAsync(app.Services);

app.Run();
//
