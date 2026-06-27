using System.Runtime.InteropServices;
using System.Text.Json;
using NuevoProducto;
using NuevoReporte;

string ruta = "productos1.json";

string infoJson = File.ReadAllText(ruta);//File.
List<Producto> ListaProductos = JsonSerializer.Deserialize<List<Producto>>(infoJson);

foreach (var i in ListaProductos)
{
    if (i.Stock < 3)
    {
        i.NecesitaRepo = true;
    } else {
        i.NecesitaRepo = false;
    }
    
}

double? valorTotalStock;
List<Reporte> NuevaLista = new();
foreach (var item in ListaProductos)
{
    Console.WriteLine($"Id: {item.Id}");
    Console.WriteLine($"Nombre: {item.Nombre}");
    Console.WriteLine($"Precio: {item.Precio}");
    Console.WriteLine($"Stock: {item.Stock}");
    Console.WriteLine($"Categoria: {item.Categoria}");
    Console.WriteLine($"Reposicion: {item.NecesitaRepo}");
    valorTotalStock = item.Precio * item.Stock;
    Console.WriteLine($"Valor total: {valorTotalStock}");

    NuevaLista.Add(new Reporte {Nombre = item.Nombre, ValorTotalStock = valorTotalStock, NecesitaRepo = item.NecesitaRepo});
    /*foreach (var j in NuevaLista)
    {
        Console.WriteLine("Funciona");
        NuevaLista.Add(item.Nombre);
        j.Nombre = item.Nombre;
        j.ValorTotalStock = valorTotalStock;
        j.NecesitaRepo = item.NecesitaRepo;
    }*/
}

Console.WriteLine("Reporte");
foreach (var aux in NuevaLista)
{
    Console.WriteLine($"Nombre: {aux.Nombre}");
    Console.WriteLine($"Valor total: {aux.ValorTotalStock}");
    Console.WriteLine($"Reposicion: {aux.NecesitaRepo}");
}

string reporteJson = JsonSerializer.Serialize<List<Reporte>>(NuevaLista);

File.WriteAllText("Reporte.json", reporteJson);




