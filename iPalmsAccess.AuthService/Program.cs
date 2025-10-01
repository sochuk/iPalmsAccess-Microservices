using iPalmsAccess.AuthService.Data;
using iPalmsAccess.AuthService.Services;
using iPalmsAccess.AuthService.Workers;
using iPalmsAccess.Entity.AM.Context;
using iPalmsAccess.Entity.Audit.Context;
using iPalmsAccess.Entity.Context;
using iPalmsAccess.Shared.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Swashbuckle.AspNetCore.Swagger;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var MyAllowSpecificOrigins = "_allowOrigin";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
        policy =>
        {
            policy.WithOrigins("http://10.99.14.89:5000", "http://localhost:9083", "https://localhost:9083", "http://pmsdev.eaglehighplantations.com") 
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});
// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.File("C:\\Logs\\iPalmsAccess.AuthService.log", rollingInterval: RollingInterval.Day)
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddRouting(options => options.LowercaseUrls = true);

// Configure Swagger - Internal service documentation
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "iPalmsAccess AuthService API",
        Version = "v1",
        Description = "Authentication and Authorization microservice for iPalmsAccess system. This service should be accessed via ApiGateway.",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "iPalmsAccess Team",
            Email = "support@ipalmsaccess.com"
        }
    });

    // Add JWT Authentication to Swagger
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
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

    // Include XML comments if available
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

// Database Context
builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MainDb") ?? throw new InvalidOperationException("Database connection string not configured")));

builder.Services.AddDbContext<AMContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MainDb") ?? throw new InvalidOperationException("Database connection string not configured")));
builder.Services.AddDbContext<AuditContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MainDb") ?? throw new InvalidOperationException("Database connection string not configured")));
builder.Services.AddDbContext<PMSContextEstate>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MainDb") ?? throw new InvalidOperationException("Database connection string not configured")));
builder.Services.AddDbContext<PMSContextHO>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MainDb")
            ?? throw new InvalidOperationException("Database connection string not configured"),
        sqlOptions => sqlOptions.UseNetTopologySuite() 
    )
);
// Distributed SQL Server Cache
builder.Services.AddDistributedSqlServerCache(options =>
{
    options.ConnectionString = builder.Configuration.GetConnectionString("MainDb") ?? throw new InvalidOperationException("Database connection string not configured");
    options.SchemaName = "dbo";
    options.TableName = "DistributedCache";
});

// Add Memory Cache for local caching
builder.Services.AddMemoryCache();

builder.Services.AddHttpClient();

// JWT Authentication - aligned with ApiGateway
var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured in appsettings");
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];
var key = Encoding.ASCII.GetBytes(jwtKey);
var jwtSettings = builder.Configuration.GetSection("Jwt");
JwtTokenRepository.SIGNKEY = jwtKey;
JwtTokenRepository.ISSUER = jwtIssuer;
JwtTokenRepository.AUDIENCE = jwtAudience;

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ClockSkew = TimeSpan.Zero
    };

    x.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            Log.Warning("JWT Authentication failed: {Error}", context.Exception.Message);
            return Task.CompletedTask;
        },


        OnTokenValidated = context =>
        {
            if (context.HttpContext.Request.Headers.TryGetValue("Authorization", out var authHeader))
            {
                var token = authHeader.ToString();
                if (token.StartsWith("bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    token = token.Substring(7);
                    var sessionService = context.HttpContext.RequestServices.GetRequiredService<UserSessionService>();
                    if (!sessionService.IsTokenValid(token)) context.Fail("Invalid or revoked token");
                    
                }   
                else context.Fail("Invalid or revoked token");
                
            }
            else context.Fail("Invalid or revoked token");
            
            return Task.CompletedTask;
        }
    };
});

// Authorization
builder.Services.AddAuthorization();

// Custom Services
builder.Services.AddScoped<AuthenticationService>();
builder.Services.AddScoped<IMessageQueueService, MessageQueueService>();
builder.Services.AddScoped<IBackgroundTaskQueue, BackgroundTaskQueue>();
builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddScoped<UnitStructureService>();
builder.Services.AddScoped<AuthorizationService>();
builder.Services.AddSingleton<UserSessionService>();
builder.Services.AddHostedService<MessageQueueWorker>();

// Comprehensive Health Checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AuthDbContext>("database")
    .AddCheck("sqlserver", () => {
        try
        {
            using var connection = new Microsoft.Data.SqlClient.SqlConnection(builder.Configuration.GetConnectionString("MainDb") ?? throw new InvalidOperationException("Database connection string not configured"));
            connection.Open();
            return HealthCheckResult.Healthy("SQL Server connection is healthy");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("SQL Server connection failed", ex);
        }
    })
    .AddCheck("self", () => HealthCheckResult.Healthy("AuthService is running"))
    .AddCheck("readiness", () => HealthCheckResult.Healthy("AuthService is ready"))
    .AddCheck("liveness", () => HealthCheckResult.Healthy("AuthService is alive"));

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseCors(MyAllowSpecificOrigins);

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

// Swagger - Available for internal development/debugging
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "iPalmsAccess AuthService API v1");
    c.RoutePrefix = "swagger";
    c.DocumentTitle = "iPalmsAccess AuthService API - Internal";
    c.DisplayRequestDuration();
});

app.UseRouting();

// Add CORS before

app.UseCors("AllowApiGateway");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Map swagger endpoints without authentication
app.MapGet("/swagger/v1/swagger.json", (HttpContext context) =>
{
    var swaggerProvider = context.RequestServices.GetRequiredService<ISwaggerProvider>();
    var swagger = swaggerProvider.GetSwagger("v1");
    return Results.Json(swagger);
}).AllowAnonymous();

Log.Information("iPalmsAccess AuthService started successfully");
app.Run();