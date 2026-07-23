using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.Validators;
using FitTrack.Common.Settings;
using FitTrack.DataAccess;
using FitTrack.DataAccess.Mappers;
using FitTrack.DataAccess.Models;
using FitTrack.DataAccess.Repositories.Implementations;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Domain.Entities;
using FitTrack.Services.Implementations;
using FitTrack.Services.Interfaces;
using FitTrack.Web.Middleware;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;


// Bootstrap logger
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

Log.Information("FitTrack API is starting up...");

try
{

    var builder = WebApplication.CreateBuilder(args);

    // Replace the default ASP.NET Core logging with Serilog.
    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());


    // Register the mappers
    builder.Services.AddScoped<IEntityMapper<User, UserEM>, UserMapper>();

    // Register the repositories
    builder.Services.AddScoped<IAuthRepository, AuthRepository>();

    // Register the services
    builder.Services.AddScoped<IAuthService, AuthService>();

    // Register the validators
    builder.Services.AddScoped<AbstractValidator<RegisterUserRequest>, RegisterUserRequestValidator>();
    builder.Services.AddScoped<AbstractValidator<LoginUserRequest>, LoginUserRequestValidator>();

    // Bind the EmailSettings section from appsettings.json + User Secrets into a typed object
    builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

    // Register SmtpEmailSender as the implementation of IEmailSender<UserEM>
    // Identity will automatically call it during registration, forgot password, etc.
    builder.Services.AddTransient<IEmailSender<UserEM>, SmtpEmailSender>();
    builder.Services.AddTransient<IEmailService, SmtpEmailSender>();

    // Add DbContext
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    builder.Services.AddDbContext<FitTrackDbContext>(options =>
        options.UseSqlServer(connectionString, sqlOption =>
        {
            sqlOption.MigrationsAssembly("FitTrack.DataAccess");
        })
    );

    // Add Identity API Endpoints

    builder.Services.AddAuthorization();
    builder.Services.AddIdentityApiEndpoints<UserEM>().AddEntityFrameworkStores<FitTrackDbContext>();

    builder.Services.AddControllers();

    builder.Services.AddOpenApi();

    // CORS
    // Read allowed origins from config — different per environment (dev vs production)
    var allowedOrigins = builder.Configuration
        .GetSection("Cors:AllowedOrigins")
        .Get<string[]>() ?? [];
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("FitTrackCorsPolicy", policy =>
        {
            policy
                .WithOrigins(allowedOrigins)
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials();
        });
    });

    var app = builder.Build();

    // Global Exception Handler 
    app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

    // HTTP Request Logging 
    // Automatically logs every incoming request with method, path, status code
    // and response time.
    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate =
            "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.000}ms";
    });

    // CORS
    app.UseCors("FitTrackCorsPolicy");

    // Swagger
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/openapi/v1.json", "FitTrack API");
        });
    }

    // Map Identity API Endpoints
    app.MapIdentityApi<UserEM>();

    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    Log.Information("FitTrack API started. Listening for requests...");

    app.Run();

}
catch (HostAbortedException)
{
    // Intentionally thrown by EF Core tools during design-time host discovery.
    // Not a real failure — swallow silently so Serilog doesn't log a false fatal error.
}
catch (Exception ex)
{
    Log.Fatal(ex, "FitTrack API failed to start.");
}
finally
{
    Log.CloseAndFlush();
}