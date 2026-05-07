namespace laboratorio13repaso.Models
{
    public class Producto
    {
        public string Codigoproducto {  get; set; } =string.Empty;
        public string Nombreproducto { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal Preciocompra { get; set; }
        public decimal Precioventa {  get; set; }

    }
}
