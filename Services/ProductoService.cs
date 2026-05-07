using laboratorio13repaso.Models;
using System.Text.Json;


namespace TiendaBlazor.Services
{
    public class ProductoService
    {
        private readonly string ruta = "Data/productos.json";

        public List<Electronico> ObtenerProductos()
        {
            if (!File.Exists(ruta))
            {
                return new List<Electronico>();
            }

            string json = File.ReadAllText(ruta);

            return JsonSerializer.Deserialize<List<Electronico>>(json)
                   ?? new List<Electronico>();
        }

        public void GuardarProducto(Electronico producto)
        {
            List<Electronico> productos = ObtenerProductos();

            productos.Add(producto);

            string json = JsonSerializer.Serialize(productos,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(ruta, json);
        }
    }
}