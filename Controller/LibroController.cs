using Microsoft.AspNetCore.Mvc;
using primerWeb.Datos;
using primerWeb.Entities;
using Microsoft.EntityFrameworkCore;


[ApiController]
    [Route ("section/libros")]
    public class LibroController : ControllerBase
{
    private readonly AplicationDbContext context;
    public LibroController(AplicationDbContext context)
    {
        this.context = context;
    }

    [HttpGet]
    public async Task<IEnumerable<Libro>> Get()
    {
        return await context.Libros.ToListAsync();
    }

    [HttpGet ("{id:int}")]
    public async Task<ActionResult<Libro>> Get (int id)
    {   
        var libro = await context.Libros.FirstOrDefaultAsync(x => x.Id == id);
        if (libro is null)
        {
            return NotFound();
        }
        return libro;
    }

    [HttpPut("{id:int}")] 
    public async Task<ActionResult> Put(int id, Libro libro) 
    {
        
        if (id != libro.Id)
        {
            return BadRequest("Los id deben coincidir");
        }

        context.Update(libro);
        await context.SaveChangesAsync(); 
        return Ok(libro);
    }

    [HttpPost]

    public async Task<IActionResult> Post(Libro libro)
    {
        context.Add(libro); 
        await context.SaveChangesAsync();
        return Ok();
    } 

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var existe = await context.Libros.Where(x => x.Id == id).ExecuteDeleteAsync();

        if (existe == 0)
        {
            return NotFound();
        }

        return Ok();    

    }



}


