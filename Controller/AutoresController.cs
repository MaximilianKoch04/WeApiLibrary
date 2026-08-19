
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using primerWeb.Datos;
using primerWeb.Entities;

[ApiController]
[Route("section/autores")]
public class AutoresController : ControllerBase
{
    private readonly AplicationDbContext context;
    public AutoresController(AplicationDbContext context)
    {
        this.context = context;
    }

    [HttpGet]
    //Ir a la base de datos, ejecutar la consulta SELECT * FROM Autores
    // , traer todas las filas y convertirlas en una lista de objetos en memoria.
    public async Task< IEnumerable<Autor>> Get()
    {
        return await context.Autores.ToListAsync();
    }

    [HttpGet ("{id:int}")]
    public async Task<ActionResult<Autor>> Get (int id)
    {   
        var autor = await context.Autores.FirstOrDefaultAsync(x => x.Id == id);
        if (autor is null)
        {
            return NotFound();
        }
        return autor;
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Put(int id, Autor autor)
    {
        if (id != autor.Id)
        {
            return BadRequest("Los id deben coincidir");
        }
        context.Update(autor);
        await context.SaveChangesAsync();
        return Ok(autor);
    }


    [HttpPost]
//Mandar la orden INSERT INTO Autores ...
//  a la base de datos y esperar a que el motor confirme 
// que el registro quedó grabado en disco (SaveChangesAsync).
    public async Task<IActionResult> Post(Autor autor)
    {
        context.Add(autor); 
        await context.SaveChangesAsync();
        return Ok();
    }
}

