using laboratorio13repaso.Models;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;


namespace laboratorio13repaso.Services
{
    public class ProductoService
    {
        private readonly string ruta;

        public ProductoService(IWebHostEnvironment env)
        {
            ruta = Path.Combine(env.ContentRootPath, "Data", "productos.json");
        }

        public List<Electronico> ObtenerProductos()
        {
            if (!File.Exists(ruta))
            {
                return new List<Electronico>();
            }

            string json = File.ReadAllText(ruta);

            return JsonSerializer.Deserialize<List<Electronico>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                   ?? new List<Electronico>();
        }

        public void GuardarProducto(Electronico producto)
        {
            Console.WriteLine($"Service: Iniciando guardado en {ruta}");
            string? directorio = Path.GetDirectoryName(ruta);
            if (!string.IsNullOrEmpty(directorio) && !Directory.Exists(directorio))
            {
                Directory.CreateDirectory(directorio);
                Console.WriteLine("Service: Directorio Data creado");
            }

            List<Electronico> productos = ObtenerProductos();

            productos.Add(producto);

            string json = JsonSerializer.Serialize(productos,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(ruta, json);
            Console.WriteLine($"Service: Archivo escrito. Total productos: {productos.Count}");
        }
    }
}