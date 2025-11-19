using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace ODataEjm.Models;
public class Categorias
{
    public int Id { get; set; }
    public string Name { get; set; } = "" ;
    public string tipo_categoria { get; set; } = "" ;
    public int id_Products { get; set; }

}
