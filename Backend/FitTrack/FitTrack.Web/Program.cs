using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.Validators;
using FitTrack.Common.Settings;
using FitTrack.DataAccess;
using FitTrack.DataAccess.Identity;
using FitTrack.DataAccess.Mappers;
using FitTrack.DataAccess.Models;
using FitTrack.DataAccess.Repositories.Implementations;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Domain.Entities;
using FitTrack.Services.Implementations;
using FitTrack.Services.Interfaces;
using FitTrack.Web.Middleware;
using FitTrack.DataAccess.Seeders;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using FitTrack.Services.Plugins;


// Bootstrap logger
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

Log.Information("FitTrack API is starting up...");

try
{

    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());


    // Register the mappers
    builder.Services.AddScoped<IEntityMapper<User, UserEM>, UserMapper>();
    builder.Services.AddScoped<IEntityMapper<UserBodyWeight, UserBodyWeightEM>, UserBodyWeightMapper>();
    builder.Services.AddScoped<IEntityMapper<UserGoal, UserGoalEM>, UserGoalMapper>();
    builder.Services.AddScoped<IEntityMapper<WorkoutPlan, WorkoutPlanEM>, WorkoutPlanMapper>();
    builder.Services.AddScoped<IEntityMapper<WorkoutDay, WorkoutDayEM>, WorkoutDayMapper>();
    builder.Services.AddScoped<IEntityMapper<Exercise, ExerciseEM>, ExerciseMapper>();
    builder.Services.AddScoped<IEntityMapper<WorkoutDayExercise, WorkoutDayExercisesEM>, WorkoutDayExerciseMapper>();
    builder.Services.AddScoped<IEntityMapper<UserWorkoutPlan, UserWorkoutPlansEM>, UserWorkoutPlanMapper>();
    builder.Services.AddScoped<IEntityMapper<UserCalorieLog, UserCalorieLogEM>, UserCalorieLogMapper>();

    // Register the repositories
    builder.Services.AddScoped<IAuthRepository, AuthRepository>();
    builder.Services.AddScoped<IUserRepository, UserRepository>();
    builder.Services.AddScoped<IUserWeightRepository, UserWeightRepository>();
    builder.Services.AddScoped<IUserGoalRepository, UserGoalRepository>();
    builder.Services.AddScoped<IWorkoutPlanRepository, WorkoutPlanRepository>();
    builder.Services.AddScoped<IExerciseRepository, ExerciseRepository>();
    builder.Services.AddScoped<IUserCalorieLogRepository, UserCalorieLogRepository>();

    // Register the services
    builder.Services.AddScoped<IAuthService, AuthService>();
    builder.Services.AddScoped<IUserService, UserService>();
    builder.Services.AddScoped<IUserWeightService, UserWeightService>();
    builder.Services.AddScoped<IUserGoalService, UserGoalService>();
    builder.Services.AddScoped<IEmailService, SmtpEmailSender>();
    builder.Services.AddScoped<IWorkoutPlanService, WorkoutPlanService>();
    builder.Services.AddScoped<IExerciseService, ExerciseService>();
    builder.Services.AddScoped<IChatbotService, ChatbotService>();
    builder.Services.AddScoped<ICalorieService, CalorieService>();
    builder.Services.AddScoped<DataSeeder>();

    builder.Services.AddTransient<Kernel>(sp =>
    {
        var kernelBuilder = Kernel.CreateBuilder();
        //kernelBuilder.AddGoogleAIGeminiChatCompletion("gemini-3.6-flash", sp.GetRequiredService<IConfiguration>()["Gemini:ApiKey"] ?? "DUMMY_KEY");
        kernelBuilder.AddOpenAIChatCompletion(
            modelId: "llama3.1:8b",
            apiKey: "irrelevant",
            endpoint: new Uri("http://host.docker.internal:11434/v1")
        );
        var workoutRepo = sp.GetRequiredService<IWorkoutPlanRepository>();
        var exerciseRepo = sp.GetRequiredService<IExerciseRepository>();
        kernelBuilder.Plugins.AddFromObject(new FitnessPlugin(workoutRepo, exerciseRepo));

        return kernelBuilder.Build();
    });

    builder.Services.AddTransient<IChatCompletionService>(sp =>
    {
        var kernel = sp.GetRequiredService<Kernel>();
        return kernel.GetRequiredService<IChatCompletionService>();
    });

    // Register the validators
    builder.Services.AddScoped<AbstractValidator<RegisterUserRequest>, RegisterUserRequestValidator>();
    builder.Services.AddScoped<AbstractValidator<LoginUserRequest>, LoginUserRequestValidator>();
    builder.Services.AddScoped<AbstractValidator<UpdateUserRequest>, UpdateUserRequestValidator>();
    builder.Services.AddScoped<AbstractValidator<AddUserWeightRequest>, AddUserWeightRequestValidator>();
    builder.Services.AddScoped<AbstractValidator<ChangePasswordRequest>, ChangePasswordRequestValidator>();
    builder.Services.AddScoped<AbstractValidator<CreateUserGoalRequest>, CreateUserGoalRequestValidator>();
    builder.Services.AddScoped<AbstractValidator<UpdateUserGoalStatusRequest>, UpdateUserGoalStatusRequestValidator>();
    builder.Services.AddScoped<AbstractValidator<CreateWorkoutPlanRequest>, CreateWorkoutPlanRequestValidator>();
    builder.Services.AddScoped<AbstractValidator<UpdateWorkoutPlanRequest>, UpdateWorkoutPlanRequestValidator>();
    builder.Services.AddScoped<AbstractValidator<AddWorkoutDayRequest>, AddWorkoutDayRequestValidator>();
    builder.Services.AddScoped<AbstractValidator<UpdateWorkoutDayRequest>, UpdateWorkoutDayRequestValidator>();
    builder.Services.AddScoped<AbstractValidator<AddExerciseToDayRequest>, AddExerciseToDayRequestValidator>();
    builder.Services.AddScoped<AbstractValidator<UpdateExerciseInDayRequest>, UpdateExerciseInDayRequestValidator>();
    builder.Services.AddScoped<AbstractValidator<FitTrack.Business.DTOs.Dto.ChatMessageDto>, ChatMessageDtoValidator>();
    builder.Services.AddScoped<AbstractValidator<ChatRequest>, ChatRequestValidator>();
    builder.Services.AddScoped<AbstractValidator<AddCalorieLogRequest>, AddCalorieLogRequestValidator>();

    // Bind configuration sections to strongly typed settings classes
    builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
    builder.Services.Configure<ClientSettings>(builder.Configuration.GetSection("ClientSettings"));
    builder.Services.Configure<FileStorageSettings>(builder.Configuration.GetSection("FileStorageSettings"));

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
    builder.Services.AddIdentityApiEndpoints<UserEM>()
        .AddEntityFrameworkStores<FitTrackDbContext>()
        .AddErrorDescriber<CustomIdentityErrorDescriber>();

builder.Services.AddControllers();


    // Model Binding Error Handling
    // By default, [ApiController] returns ASP.NET Core's raw ValidationProblemDetails
    // when JSON deserialization fails (wrong types, malformed values, etc.).
    // This overrides that behavior to match our existing error response format
    // and replaces technical JSON parsing messages with clean user-friendly ones.
    builder.Services.Configure<ApiBehaviorOptions>(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(kvp => kvp.Value?.Errors.Count > 0)
                .SelectMany(kvp => kvp.Value!.Errors.Select(error =>
                {
                    // Detect if this is a model binding error (JSON deserialization failure)
                    // vs a validation error (FluentValidation / DataAnnotations).
                    var isBindingError = error.Exception is not null
                                      || kvp.Key.StartsWith("$.")
                                      || kvp.Key == "request";
                    if (!isBindingError)
                        return error.ErrorMessage;
                    var fieldName = kvp.Key.StartsWith("$.") ? kvp.Key[2..] : kvp.Key;
                    return fieldName is "$" or "request" or ""
                        ? "The request body contains invalid or malformed data."
                        : $"The value provided for '{fieldName}' is invalid or has an incorrect format.";
                }))
                .Where(msg => !string.IsNullOrWhiteSpace(msg))
                .ToList();

            return new BadRequestObjectResult(new
            {
                message = "Validation failed",
                errors
            });
        };
    });

    builder.Services.AddOpenApi(options =>
    {
        options.AddDocumentTransformer((document, context, cancellationToken) =>
        {
            document.Components ??= new OpenApiComponents();
            document.Components.SecuritySchemes.Add("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer", // Must be lower case
                BearerFormat = "JWT",
                Description = "JWT Authorization header using the Bearer scheme."
            });
            document.SecurityRequirements.Add(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                },
                Array.Empty<string>()
            }
        });
            return Task.CompletedTask;
        });
    });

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


    // JWT Authentication Configuration

    // Bind JwtSettings for DI
    builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

    // Register our custom JWT Generator
    builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

    // Configure JWT Bearer Authentication
    var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>() ?? new JwtSettings();
    var key = System.Text.Encoding.UTF8.GetBytes(jwtSettings.Secret);

    builder.Services.AddAuthentication(options =>
    {
        // Override the default Identity scheme to use JWT instead of Cookies for our API
        options.DefaultAuthenticateScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

    builder.Services.AddRateLimiter(options =>
    {
        options.AddFixedWindowLimiter("AuthPolicy", opt =>
        {
            opt.PermitLimit = 5;
            opt.Window = TimeSpan.FromMinutes(1);
            opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            opt.QueueLimit = 2;
        });
        options.AddFixedWindowLimiter("ChatPolicy", opt =>
        {
            var chatPermitLimit = builder.Configuration.GetValue<int>("RateLimiting:ChatPolicy:PermitLimit", 15);
            opt.PermitLimit = chatPermitLimit;
            opt.Window = TimeSpan.FromMinutes(1);
            opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            opt.QueueLimit = 2;
        });
        options.AddFixedWindowLimiter("CaloriesPolicy", opt =>
        {
            opt.PermitLimit = 10;
            opt.Window = TimeSpan.FromMinutes(1);
            opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            opt.QueueLimit = 2;
        });
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    });

    var app = builder.Build();

    // Global Exception Handler
    app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

    app.UseStaticFiles();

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

    // app.UseHttpsRedirection();

    app.UseRateLimiter();

    app.UseAuthentication();

    app.UseAuthorization();

    app.MapControllers();

    Log.Information("FitTrack API started. Listening for requests...");

    using (var scope = app.Services.CreateScope())
    {
        var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
        await seeder.SeedAsync();
    }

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

public partial class Program { }
