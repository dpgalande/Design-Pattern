using CommandDesignPatternWebApiDemo.Commands;
using CommandDesignPatternWebApiDemo.Data;
using CommandDesignPatternWebApiDemo.Handlers;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ======================================
// 1. DATABASE REGISTRATION
// ======================================

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

// ======================================
// 2. COMMAND HANDLER REGISTRATION
// ======================================

builder.Services.AddScoped<
    ICommandHandler<CreateEmployeeCommand, int>,
    CreateEmployeeCommandHandler>();

builder.Services.AddScoped<
    ICommandHandler<UpdateEmployeeCommand, bool>,
    UpdateEmployeeCommandHandler>();

builder.Services.AddScoped<
    ICommandHandler<DeleteEmployeeCommand, bool>,
    DeleteEmployeeCommandHandler>();

// ======================================
// 3. CONTROLLER REGISTRATION
// ======================================

builder.Services.AddControllers();

// ======================================
// 4. SWAGGER REGISTRATION
// ======================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

var app = builder.Build();

// ======================================
// 5. SWAGGER CONFIGURATION
// ======================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "Command Pattern API V1");

        options.RoutePrefix = "swagger";
    });
}

// ======================================
// 6. MIDDLEWARE CONFIGURATION
// ======================================

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();