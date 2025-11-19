using ODataEjm.Data;
using ODataEjm.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Results;
using Microsoft.AspNetCore.OData.Formatter;


namespace ODataEjm.Controllers;
 //se toma ODatacontroller para aprovechar las funcionalidades ya que permite que este frameword configure automaticamente las rutas
public class CategoriasController : ODataController
{
    private readonly AppDbContext _context;
    public CategoriasController(AppDbContext context) => _context = context;

    // URL GET para consulta general http://localhost:5139/odata/Categorias
    [EnableQuery]
    
    public IQueryable<Categorias> Get() => _context.Categorias;

   //URL GET para consulta en especifica http://localhost:5139/odata/Categoria(id)
    [EnableQuery]
    public SingleResult<Categorias> Get([FromODataUri] int key) =>
        SingleResult.Create(_context.Categorias.Where(c => c.Id == key));

    // URL POST para agregar http://localhost:5139/odata/Categorias
    public IActionResult Post([FromBody] Categorias categorias)
    {
        _context.Categorias.Add(categorias);
        _context.SaveChanges();
        return Created(categorias);
    }
    // URL PUT para actualizar http://localhost:5139/odata/Categorias(id)
    public IActionResult Put([FromODataUri] int key, [FromBody] Categorias update)
    {
        var categorias = _context.Categorias.Find(key);
        if (categorias == null) return NotFound();
        categorias.Name = update.Name;
        categorias.tipo_categoria = update.tipo_categoria;
        _context.SaveChanges();
        return Updated(categorias);
    }
    //URL para eliminar http://localhost:5139/odata/Categorias(id)
    public IActionResult Delete([FromODataUri] int key)
    {
        var categorias = _context.Categorias.Find(key);
        if (categorias == null) return NotFound();
        _context.Categorias.Remove(categorias);
        _context.SaveChanges();
        return NoContent();
    }
}
