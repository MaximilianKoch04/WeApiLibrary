
using Microsoft.EntityFrameworkCore;
using primerWeb.Datos;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
//Inicio area de servicios

builder.Services.AddControllers().AddJsonOptions(opciones => opciones.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);



builder.Services.AddDbContext<AplicationDbContext>(opciones
 =>opciones.UseSqlServer("name=DefaultConnection"));


var app = builder.Build();
//Fin de area de servicios

//area de middleware

app.MapControllers();   

app.Run();
