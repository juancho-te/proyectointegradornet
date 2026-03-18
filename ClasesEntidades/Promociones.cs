using System;
using System.Collections.Generic;
using System.Text;

namespace ClasesEntidades
{
    public class Promociones
    {
        public int Id_promo { get; set; }
        public ICollection<Producto> Listadodeproductos { get; set; } //SE TENDRA QUE CREAR UNA TABLA EXTRA PARA PODER RELACIONAR LOS PRODUCTOS CON LAS PROMOCIONES???
        public string Tipodepromo { get; set; }
        public double Descuento { get; set; }
        public Producto Id_producto { get; set; }

    }
}
