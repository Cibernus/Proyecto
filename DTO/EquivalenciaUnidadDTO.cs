using AbarrotesRS.BasedeDatos.Models;

namespace AbarrotesRS.DTO
{
    public class EquivalenciaUnidadDTO
    {

        public string claveProducto { get; set; }
        public string claveUnidadCompra { get; set; }

        // Atributos
        public decimal factor_conversion { get; set; } 
        public string unidad_base { get; set; } 

        // Propiedades de Navegación
        public virtual ProductoEntity Producto { get; set; }
        public virtual UnidadCompraEntity UnidadCompra { get; set; }

    }
}
