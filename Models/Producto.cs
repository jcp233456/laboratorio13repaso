namespace laboratorio13repaso.Models
{
    public class Producto
    {
        public int Codigo {  get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta {  get; set; }

    }
}
