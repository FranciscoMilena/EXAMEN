using Microsoft.EntityFrameworkCore;
using ODataEjm.Models;

namespace ODataEjm.Data;

// DbContex se hereda del EFC de Microsoft ya que es un puente entre el codigo 
// estableciendo conexion con la DB y usando CRUD
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    // Conjunto de datos (tabla) para los Productos
    public DbSet<Product> Products { get; set; }
    
    // Conjunto de datos (tabla) para los Gatos. ¡LÍNEA AGREGADA!
    public DbSet<Stock> Stock { get; set; } 
    public DbSet<Categorias> Categorias { get; set; } 

}