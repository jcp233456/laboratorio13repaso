using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace laboratorio13repaso.Models
{
    public class Alimento: Producto
    {
        public DateTime Fechavencimiento { get; set; }
        public string Unidadmedida { get; set; } = string.Empty;
    }
}
