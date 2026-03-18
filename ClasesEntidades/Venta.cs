using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ClasesEntidades
{
    public class Venta
    {
        public int Id_venta { get; set; }
        public int Id_empleado { get; set; }
        public DateTime Fecha_venta { get; set; }
        public List<Producto> Listadodeproductos { get; set; } //SE TENDRA QUE CREAR UNA TABLA EXTRA PARA PODER RELACIONAR LOS PRODUCTOS VENDIDOS?
        [Range(0,double.MaxValue)]
        public double Monto { get; set; }
        [Required]
        public string Tipodeventa { get; set; }
        [Required(ErrorMessage = "El numero de comprobante es obligatorio")]
        public int Numerodecomprobante { get; set; }
        public string Formadepago { get; set; }
        public bool disponible { get; set; }

    }
}
