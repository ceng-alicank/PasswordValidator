using FluentValidation;
using FluentValidation.AspNetCore;
using PasswordValidator.API.Middlewares;
using PasswordValidator.Application.Interfaces;
using PasswordValidator.Application.Services;
using PasswordValidator.Application.Validators;
using PasswordValidator.Domain.Rules;
using PasswordValidator.Infrastructure.Logging;
using PasswordValidator.Domain.Interfaces;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = context =>
        new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(
            PasswordValidator.Application.DTOs.ApiResponse<string>.Fail("Invalid password request."));
});
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<PasswordRequestValidator>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<IPasswordRule, MinLengthRule>();
builder.Services.AddScoped<IPasswordRule, DigitRule>();
builder.Services.AddScoped<IPasswordRule, SpecialCharRule>();
builder.Services.AddScoped<IPasswordRule, LowercaseRule>();
builder.Services.AddScoped<IPasswordRule, UppercaseRule>();
builder.Services.AddScoped<ILogService, LogService>();
builder.Services.AddScoped<IPasswordValidatorService, PasswordValidatorService>();




var app = builder.Build();
app.UseMiddleware<GlobalExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
