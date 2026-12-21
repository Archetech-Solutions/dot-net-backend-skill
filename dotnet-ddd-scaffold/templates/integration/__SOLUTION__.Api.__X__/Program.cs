using Microsoft.AspNetCore.Mvc.Authorization;
using Serilog;
using System.Reflection;
using __SOLUTION__.Endpoints.Services;
using __SOLUTION__.Endpoints.Services.Correlation;
using __SOLUTION__.Endpoints.Services.Correlation.Logging;
using __SOLUTION__.Endpoints.Services.__X__;
using __SOLUTION__.Infrastructure.__X__;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddHttpContextAccessor();

builder.Logging.ClearProviders();

builder.Services.AddControllers();

builder.Host.UseSerilog((_, config) =>
{
    config.Enrich.WithCorrelationIdHeader(CorrelationIdMiddleware.Header)
        .Enrich.FromLogContext()
        .ReadFrom.Configuration(builder.Configuration);
});

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestHeadersTotalSize = 1048576;
    serverOptions.Limits.MaxRequestBodySize = 1048576;
});

builder.Services.AddControllers(options => options.Filters.Add(new AuthorizeFilter()))
    .AddApplicationPart(Assembly.Load(new AssemblyName("__SOLUTION__.Endpoints.Services")))
    .AddApplicationPart(Assembly.Load(new AssemblyName("__SOLUTION__.Endpoints.Services.__X__")));

builder.Services.Add__XID__ConfigOptions(builder);

// Add Configuration Options

//Services for Infrastructure layer
builder.Services.Add__XID__InfrastructureServices();


//Services for API/Application layer
builder.Services.Add__XID__ApplicationServices(builder);

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.Add__XID__SwaggerGenWithAuth();

//using (var serviceProvider = builder.Services.BuildServiceProvider()!)
//{
//    using var scope = serviceProvider.GetRequiredService<IServiceScopeFactory>().CreateScope();
//    var context = scope.ServiceProvider.GetService<AppDbContext>()!;
//    context.Database.Migrate(); ;
//}

var app = builder.Build();

ILogger<Program> logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("**** HOST CREATED ****");

app.UseCorrelationIdMiddleware();

var enableSwaggerValue = builder
    .Configuration
    .GetSection("enableSwagger")
    .Value;

var enableSwagger = !string.IsNullOrEmpty(enableSwaggerValue) && bool.Parse(enableSwaggerValue);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || enableSwagger)
{
    app.Use__XID__SwaggerWithAuth();
    app.Use__XID__ReDocWithAuth();
    app.Use__XID__ScalarApiReferenceWithAuth();
}

app.UseSerilogRequestLogging();

app.UseCors(options => options
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader());

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => Results.Redirect("/index.html"));

app.MapControllers();

app.Run();
