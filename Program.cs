using _20241930024_EldaVelasquez_WebApiCRUDLibros.Application.Services;
using _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Interfaces;
using _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Services;
using _20241930024_EldaVelasquez_WebApiCRUDLibros.Infrastructure.Data;
using _20241930024_EldaVelasquez_WebApiCRUDLibros.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IElementoRepository, ElementoRepository>();

builder.Services.AddScoped<CategoriaDomainService>();
builder.Services.AddScoped<ElementoDomainService>();

builder.Services.AddScoped<CategoriaAppService>();
builder.Services.AddScoped<ElementoAppService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
