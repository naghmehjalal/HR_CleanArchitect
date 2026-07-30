using Core.Application;
using Infrastructure.Identity;
using Infrastructure.Persistence;
using Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddIdentityServices(builder.Configuration);
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddServiseServices(builder.Configuration);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("CorsPolicy", policy =>
//    {
//        if (builder.Environment.IsDevelopment())
//        {
//            policy.AllowAnyOrigin()
//                  .AllowAnyHeader()
//                  .AllowAnyMethod();
//        }
//        else
//        {
//            policy.WithOrigins("https://mydomain.com")
//                  .AllowAnyHeader()
//                  .AllowAnyMethod();
//        }
//    });
//});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
//app.UseCors("CorsPolicy");
app.MapControllers();

app.Run();
