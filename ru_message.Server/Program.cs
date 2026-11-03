using ru_message.Shared.Models;
using ru_message.Server.Controllers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddScoped<Scoped_Data>();
builder.Services.AddScoped<ICode, GenCode>();
builder.Services.AddScoped<IdbConnect, dbConnect>();
builder.Services.AddScoped<IGetCode, GetCode>();
builder.Services.AddScoped<IData, GetData>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCors("AllowAll");

app.MapControllers();

app.Run();
