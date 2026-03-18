using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClasesEntidades
{
    public class Producto
    {
        public int Id_producto { get; set; }
        [Required(ErrorMessage = "El tipo del producto es obligatorio.")]
        public string? Tipodeproducto { get; set; }
        [MaxLength(50, ErrorMessage = "Maximo 50 caracteres"), MinLength(10, ErrorMessage = "Minimo 5 carcteres")]]
        public String Descripcion { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad de productos debe ser un número positivo.")]
        [Display(Name = "Cantidad de Productos")] 
        public int Cantidaddeproductos { get; set; }

        [Display(Name = "Fecha de Alta")]
        public DateTime Fechaalta { get; set; }
        [Range(1.0, int.MaxValue, ErrorMessage = "Debe tener un precio superior a 0")]
        public double Precio { get; set; }
        [Required(ErrorMessage = "El tipo del producto es obligatorio.")]
        [MaxLength(20,ErrorMessage ="Maximo 20 caracteres"), MinLength(5,ErrorMessage ="Minimo 5 carcteres")]
        public String? Ubicacion { get; set; }
        public bool Promocionable { get; set; }
        [DefaultValue(true)]
        public bool Disponible { get; set; }
        public List<Venta> Venta { get; set; }
        [ForeignKey ("Id_Juego")]
        public Juego Juego { get; set; }
       
        public Promociones Promociones { get; set; }
        public int Id_promo { get; set; }


    }

}
