//using Core.Application;
//using Infrastructure.Identity;
//using Infrastructure.Persistence;
//using Infrastructure.Services;
//using WebAPI.Middlewares;
////---------------------------------------------------------
//var builder = WebApplication.CreateBuilder(args);

//// =========================
//// Add Services
//// =========================

//// Controllers
//builder.Services.AddControllers();

//// Swagger
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//// Application Layer
//builder.Services.AddApplicationServices();

//// Infrastructure Layer
//builder.Services.AddIdentityServices(builder.Configuration);
//builder.Services.AddPersistence(builder.Configuration);
//builder.Services.AddServiceServices(builder.Configuration);

//// CORS
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowAll", policy =>
//    {
//        policy
//            .AllowAnyOrigin()
//            .AllowAnyMethod()
//            .AllowAnyHeader();
//    });

//    options.AddPolicy("ForProduction", policy =>
//    {
//        policy
//            .WithOrigins("https://hr.yourcompany.com")
//            .AllowAnyMethod()
//            .AllowAnyHeader();
//    });
//});
//var app = builder.Build();
//// =========================
//// Configure Pipeline
//// =========================

//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();

//if (app.Environment.IsDevelopment())
//    app.UseCors("AllowAll");
//else if (app.Environment.IsProduction())
//    app.UseCors("ForProduction");

//app.UseMiddleware<ExceptionHandlingMiddleware>();

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllers();

//app.Run();

using Core.Application;
using Infrastructure.Identity;
using Infrastructure.Persistence;
using Infrastructure.Services;
using Microsoft.OpenApi;
using WebAPI.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// =========================
// Services
// =========================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "توکن JWT را وارد کنید (بدون پیشوند Bearer)"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

builder.Services.AddApplicationServices();
builder.Services.AddIdentityServices(builder.Configuration);
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddServiceServices(builder.Configuration);

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("Default", policy =>
    {
        if (builder.Environment.IsDevelopment())
            policy.AllowAnyOrigin();
        else
            policy.WithOrigins(allowedOrigins);

        policy.AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

// =========================
// Pipeline
// =========================
app.UseMiddleware<ExceptionHandlingMiddleware>(); // اولین Middleware

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("Default");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();