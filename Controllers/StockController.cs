using ODataEjm.Data;
using ODataEjm.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Results;
using Microsoft.AspNetCore.OData.Formatter;


namespace ODataEjm.Controllers;
 //se toma ODatacontroller para aprovechar las funcionalidades ya que permite que este frameword configure automaticamente las rutas
public class StockController : ODataController
{
    private readonly AppDbContext _context;
    public StockController(AppDbContext context) => _context = context;

    // URL GET para consulta general http://localhost:5139/odata/Stock
    [EnableQuery]
    
    public IQueryable<Stock> Get() => _context.Stock;

   //URL GET para consulta en especifica http://localhost:5139/odata/Stock(id)
    [EnableQuery]
    public SingleResult<Stock> Get([FromODataUri] int key) =>
        SingleResult.Create(_context.Stock.Where(s => s.Id == key));

    // URL POST para agregar http://localhost:5139/odata/Stock
    public IActionResult Post([FromBody] Stock stock)
    {
        _context.Stock.Add(stock);
        _context.SaveChanges();
        return Created(stock);
    }
    // URL PUT para actualizar http://localhost:5139/odata/Stock(id)
    public IActionResult Put([FromODataUri] int key, [FromBody] Stock update)
    {
        var stock = _context.Stock.Find(key);
        if (stock == null) return NotFound();
        stock.Cantidad = update.Cantidad;
        _context.SaveChanges();
        return Updated(stock);
    }
    //URL para eliminar http://localhost:5139/odata/Stock(id)
    public IActionResult Delete([FromODataUri] int key)
    {
        var stock = _context.Stock.Find(key);
        if (stock == null) return NotFound();
        _context.Stock.Remove(stock);
        _context.SaveChanges();
        return NoContent();
    }
}
