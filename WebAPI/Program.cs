using Core.Application;
using Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddApplication();
//builder.Services.ConfigureIdentityServices(builder.Configuration);
builder.Services.AddPersistence(builder.Configuration);
//builder.Services.ConfigureServiseServices(builder.Configuration);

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

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();
//app.UseCors("CorsPolicy");
app.MapControllers();

app.Run();
