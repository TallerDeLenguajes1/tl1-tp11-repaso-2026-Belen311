namespace NuevoProducto;

public class Producto
{
    public double? Id { get; set; }
    public string? Nombre { get; set; }
    public double? Precio { get; set; }
    public double? Stock { get; set; }
    public string? Categoria { get; set; }
    public bool NecesitaRepo { get; set; }
}