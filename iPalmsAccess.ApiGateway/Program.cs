using CacheManager.Core;
using iPalmsAccess.ApiGateway.Middleware;
using iPalmsAccess.ApiGateway.Services;
using iPalmsAccess.Shared.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Ocelot.Values;
using Serilog;
using System.Text;
// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.File("C:\\Logs\\ApiGateway.log", rollingInterval: RollingInterval.Day)
    .WriteTo.Console()
    .CreateLogger();
var MyAllowSpecificOrigins = "_allowOrigin";
try
{
    Log.Information("Starting iPalmsAccess API Gateway");
    
    var builder = WebApplication.CreateBuilder(args);
    builder.Services.AddCors(options =>
    {
        options.AddPolicy(name: MyAllowSpecificOrigins,
            policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
    });

    // Add Serilog
    builder.Host.UseSerilog();


    // Add configuration
    builder.Configuration
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
        .AddJsonFile("ocelot.json", optional: false, reloadOnChange: true)
        .AddEnvironmentVariables();

    // Add services
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddRouting(options => options.LowercaseUrls = true);
    
    // Configure Swagger for API Gateway with service aggregation
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Title = "iPalmsAccess API Gateway",
            Version = "v1",
            Description = "Centralized API Gateway for iPalmsAccess microservices system",
            Contact = new Microsoft.OpenApi.Models.OpenApiContact
            {
                Name = "iPalmsAccess Team",
                Email = "support@ipalmsaccess.com"
            }
        });
    });
    
    // Add HTTP client for service discovery
    builder.Services.AddHttpClient();

    // Memory Cache
    builder.Services.AddMemoryCache();
    // Add JWT Authentication
    var jwtSettings = builder.Configuration.GetSection("Jwt");

    var secretKey = jwtSettings["Key"] ?? throw new InvalidOperationException("JWT Key not configured in appsettings");
    var issuer = jwtSettings["Issuer"];
    var audience = jwtSettings["Audience"];
    JwtTokenRepository.SIGNKEY = secretKey;
    JwtTokenRepository.ISSUER = issuer;
    JwtTokenRepository.AUDIENCE = audience;

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = issuer,
                ValidAudience = audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                ClockSkew = TimeSpan.Zero
            };

            options.Events = new JwtBearerEvents
            {
                OnAuthenticationFailed = context =>
                {
                    Log.Warning("JWT Authentication failed: {Error}", context.Exception.Message);
                    return Task.CompletedTask;
                },
                OnTokenValidated = context =>
                {
                    Log.Debug("JWT Token validated for user: {User}", context.Principal?.Identity?.Name);
                    return Task.CompletedTask;
                }
            };
        });

    // Add custom services
    //builder.Services.AddHttpClient<IHealthCheckService, HealthCheckService>();
    builder.Services.AddScoped<IHealthCheckService, HealthCheckService>();

    // Add Ocelot with CacheManager
    builder.Services.AddOcelot();

    var app = builder.Build();

    app.UseCors(MyAllowSpecificOrigins);

    // Configure the HTTP request pipeline
    app.UseSwagger();
    app.UseSwaggerUI(
        c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "iPalmsAccess API Gateway v1");

        // Add endpoints for microservices dynamically from ocelot.json
        var swaggerEndPoints = app.Configuration.GetSection("SwaggerEndPoints").GetChildren();
        foreach (var endPoint in swaggerEndPoints)
        {
            var configs = endPoint.GetSection("Config").GetChildren();
            foreach (var config in configs)
            {
                var name = config["Name"];
                var url = config["Url"];
                if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(url))
                {
                    c.SwaggerEndpoint(url, name);
                }
            }
        }

        c.RoutePrefix = "swagger";
        c.DocumentTitle = "iPalmsAccess API Gateway - All Services";
        c.DisplayRequestDuration();
        c.EnableDeepLinking();
        c.EnableFilter();
        c.ShowExtensions();
    }
    );


    // Use Health Check middleware - before Ocelot to bypass routing
    app.UseMiddleware<HealthCheckMiddleware>();

    // Use Swagger Fallback middleware - to handle when services are not available
    //app.UseMiddleware<SwaggerFallbackMiddleware>();

    // Use custom middleware
    //app.UseMiddleware<ErrorHandlingMiddleware>();
    //app.UseMiddleware<RateLimitingMiddleware>();

    // Use Serilog request logging
    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
        options.GetLevel = (httpContext, elapsed, ex) => ex != null
            ? Serilog.Events.LogEventLevel.Error
            : httpContext.Response.StatusCode > 499
                ? Serilog.Events.LogEventLevel.Error
                : Serilog.Events.LogEventLevel.Information;
    });

    // Use request/response logging middleware (only in development)
    if (app.Environment.IsDevelopment())
    {
        app.UseMiddleware<RequestResponseLoggingMiddleware>();
    }

    // Use routing middleware before authentication and authorization
    app.UseRouting();
    
    // Use Authentication
    app.UseAuthentication();
    app.UseAuthorization();


    // Map controllers (must be before Ocelot)
    app.MapControllers();
    // Use Ocelot (after mapping controllers)
    await app.UseOcelot();

    // Add a simple status endpoint - accessible before Ocelot routing
    app.MapGet("/", () => new {
        Service = "iPalmsAccess API Gateway",
        Version = "1.0.0",
        Status = "Running",
        Timestamp = DateTime.UtcNow
    });

    Log.Information("iPalmsAccess API Gateway started successfully");
    
    // Keep the application running
    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "iPalmsAccess API Gateway terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}