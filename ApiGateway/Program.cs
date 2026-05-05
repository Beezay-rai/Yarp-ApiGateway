using System;
using System.Threading.Tasks;
using ApiGateway.Data;
using ApiGateway.Middleware;
using ApiGateway.Models.Common;
using ApiGateway.Repository.Common;
using ApiGateway.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.Certificate;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.Transforms;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(op =>
{
    op.UseNpgsql(builder.Configuration.GetConnectionString("PostgresConnection"));
});


builder.Services.AddAutoMapper(op =>
{
    op.AddProfile<AutoMapperProfile>();
});

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped(typeof(YarpService<>));
builder.Services.AddSingleton<YarpConfigProviderV2>();
builder.Services.AddOptions<SystemConfigModel>()
                .Bind(builder.Configuration.GetSection("SystemConfig"));


builder.Services.AddSingleton<IProxyConfigProvider>(sp => sp.GetRequiredService<YarpConfigProviderV2>());


var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>();

builder.Services.AddCors(op =>
{
    op.AddPolicy("default", policy =>
    {
        policy.WithOrigins(allowedOrigins is { Length: > 0 }
                ? allowedOrigins
                : ["http://localhost:5011", "https://localhost:7134"])
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

builder.Services.AddControllers();
builder.Services.AddValidatorsFromAssembly(System.Reflection.Assembly.GetExecutingAssembly());
builder.Services.AddSwaggerGen();

var logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = "oidc";
        options.DefaultChallengeScheme = "oidc";
    })

    .AddJwtBearer("oidc", options =>
    {
        options.Authority = "https://localhost:5082";
        options.MetadataAddress = "https://localhost:5082/.well-known/openid-configuration";
        options.Audience = "core-api";
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = true,
            ValidateIssuer = true,
            ValidIssuer = "https://localhost:5082"
        };
        options.Events = new JwtBearerEvents()
        {
            OnAuthenticationFailed = ctx =>
            {
                logger.Information("AUTH FAILED: {Message}",ctx.Exception?.ToString());
                return Task.CompletedTask;
            },
           
        };
        
    })
    .AddCertificate(op =>
    {
        op.AllowedCertificateTypes = CertificateTypes.All;
        
    })
    ;
builder.Services.AddAuthorization();

builder.Services.AddReverseProxy()
    .AddTransforms(builderContext =>
        {
            builderContext.AddRequestTransform(async context =>
            {
                var transformer = new CustomRequestTransformer(logger);
                await transformer.ApplyAsync(context);
            });
            builderContext.AddResponseTransform(async context =>
            {
                var transformer = new CustomResponseTransformer(logger);
                await transformer.ApplyAsync(context);
            });
        }
    
    );



builder.Logging.AddSerilog(logger);
builder.Host.UseSerilog(logger);


var app = builder.Build();

logger.Information("App Starting up !");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
    await db.Database.MigrateAsync();
}

app.UseCors("default");
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();


app.MapControllers();
app.UseRouting();
app.UseWebSockets();
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapReverseProxy();


app.Run();