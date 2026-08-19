
using Microsoft.EntityFrameworkCore;
using primerWeb.Datos;

var builder = WebApplication.CreateBuilder(args);
//Inicio area de servicios

builder.Services.AddControllers();

builder.Services.AddDbContext<AplicationDbContext>(opciones
 =>opciones.UseSqlServer("name=DefaultConnection"));


var app = builder.Build();
//Fin de area de servicios

//area de middleware

app.MapControllers();   

app.Run();
