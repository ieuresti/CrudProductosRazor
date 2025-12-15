using System.ComponentModel.DataAnnotations;

namespace CrudProductosRazor.Modelos
{
    public class Producto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El {0} es requerido")]
        [StringLength(250)]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "El {0} es requerido")]
        [Range(1, 1000, ErrorMessage = "El {0} debe estar entre 1 y 1000")]
        public decimal Precio { get; set; }
        [Required(ErrorMessage = "El {0} es requerido")]
        [Range(0, int.MaxValue, ErrorMessage = "El {0} no puede ser negativo")]
        public int Stock { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
