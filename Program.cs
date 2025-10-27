using Microsoft.EntityFrameworkCore;
using ApiProduc.Models;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

String? Cadena = builder.Configuration.GetConnectionString("DefaultConnection") ?? "otra cadena ";

builder.Services.AddControllers();

builder.Services.AddDbContext<Conexiones>(opt =>
// opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));  esto es para sql Server

//opt.UseSqlServer(Cadena)); para conectar con sqlServer
opt.UseMySQL(Cadena));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUi(options =>
    {
        options.DocumentPath = "/openapi/v1.json";
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
