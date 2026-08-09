using Core.Application;
using Infrastructure.Identity;
using Infrastructure.Persistence;
using Infrastructure.Services;
using WebAPI.Middlewares;
//---------------------------------------------------------
var builder = WebApplication.CreateBuilder(args);

// =========================
// Add Services
// =========================

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Application Layer
builder.Services.AddApplicationServices();

// Infrastructure Layer
builder.Services.AddIdentityServices(builder.Configuration);
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddServiceServices(builder.Configuration);

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });

    options.AddPolicy("ForProduction", policy =>
    {
        policy
            .WithOrigins("https://hr.yourcompany.com")
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});
var app = builder.Build();
// =========================
// Configure Pipeline
// =========================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
    app.UseCors("AllowAll");
else if (app.Environment.IsProduction())
    app.UseCors("ForProduction");

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();