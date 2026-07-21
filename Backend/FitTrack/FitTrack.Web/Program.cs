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
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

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

var app = builder.Build();

// Configure the HTTP request pipeline.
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

app.Run();
