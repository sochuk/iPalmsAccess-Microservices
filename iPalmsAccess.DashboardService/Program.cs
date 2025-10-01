using iPalmsAccess.DashboardService.Services;
using iPalmsAccess.Entity.Context;
using iPalmsAccess.Entity.FileStorage.Context;
using iPalmsAccess.Entity.EHPDW.Context;
using iPalmsAccess.Shared.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Swashbuckle.AspNetCore.Swagger;
using System.Text;
using iPalmsAccess.Entity.AM.Context;


var builder = WebApplication.CreateBuilder(args);

var MyAllowSpecificOrigins = "_allowOrigin";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
        policy =>
        {
            policy.WithOrigins("http://10.99.14.89:5000", "http://localhost:9083", "https://localhost:9083", "http://pmsdev.eaglehighplantations.com")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
            }
        );

    }

);

Log.Logger = new LoggerConfiguration()
    .WriteTo.File("C:\\Logs\\iPalmsAccess.DashboardService.log", rollingInterval: RollingInterval.Day)
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddScoped<iPalmsAccess.Shared.Services.AuthorizationService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddRouting(options => options.LowercaseUrls = true);

// Configure Swagger - Internal service documentation
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "iPalmsAccess DashboardService API",
        Version = "v1",
        Description = "Dashboard microservice for iPalmsAccess system. This service should be accessed via ApiGateway.",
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
builder.Services.AddDbContext<EHPDWContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("EHPDW") ?? throw new InvalidOperationException("Database connection string not configured"), sqlOptions => sqlOptions.UseNetTopologySuite()));
builder.Services.AddDbContext<PMSContextEstate>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MainDb") ?? throw new InvalidOperationException("Database connection string not configured")));
builder.Services.AddDbContext<PMSContextHO>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MainDb")
            ?? throw new InvalidOperationException("Database connection string not configured"),
        sqlOptions => sqlOptions.UseNetTopologySuite()
    )
);

builder.Services.AddDbContext<AMContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MainDb") ?? throw new InvalidOperationException("Database connection string not configured")));
//builder.Services.AddDbContext<AMContextEstate>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("MainDb") ?? throw new InvalidOperationException("Database connection string not configured")));

// FileStorage Context - using MainDb for now (same database, FileStorage schema)
builder.Services.AddDbContext<FileStorageContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("FileStorageDb") ?? throw new InvalidOperationException("Database connection string not configured")));


// Distributed SQL Server Cache
builder.Services.AddDistributedSqlServerCache(options =>
{
    options.ConnectionString = builder.Configuration.GetConnectionString("MainDb") ?? throw new InvalidOperationException("Database connection string not configured");
    options.SchemaName = "dbo";
    options.TableName = "DistributedCache";

});

builder.Services.AddDistributedSqlServerCache(options =>
{
    options.ConnectionString = builder.Configuration.GetConnectionString("FileStorageDb") ?? throw new InvalidOperationException("Database connection string not configured");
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
            Log.Debug("JWT Token validated for user: {User}", context.Principal?.Identity?.Name);
            return Task.CompletedTask;
        }
    };
});

// Authorization
builder.Services.AddAuthorization();

// Custom Service
builder.Services.AddScoped<BJRService>();
builder.Services.AddScoped<AuthorizationService,AuthorizationService>();
builder.Services.AddScoped<UnitStructureService, UnitStructureService>();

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
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "iPalmsAccess DashboardService API v1");
    c.RoutePrefix = "swagger";
    c.DocumentTitle = "iPalmsAccess DashboardService API - Internal";
    c.DisplayRequestDuration();
});

app.UseRouting();

// Add CORS before authentication
app.UseCors("AllowApiGateway");

app.UseAuthentication();
app.UseAuthorization();

//app.Use(async (ctx, next) =>
//{
//    // Hilangkan X-Frame-Options yang memblokir iframe
//    ctx.Response.Headers.Remove("X-Frame-Options");
//    // Izinkan di-embed oleh flutter web yang berjalan di port-port dev umum
//    ctx.Response.Headers["Content-Security-Policy"] =
//        "frame-ancestors 'self' http://localhost:*";
//    await next();
//});

app.MapControllers();

// Map swagger endpoints without authentication
app.MapGet("/swagger/v1/swagger.json", (HttpContext context) =>
{
    var swaggerProvider = context.RequestServices.GetRequiredService<ISwaggerProvider>();
    var swagger = swaggerProvider.GetSwagger("v1");
    return Results.Json(swagger);
}).AllowAnonymous();

Log.Information("iPalmsAccess DashboardService started successfully");

app.Run();