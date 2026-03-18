using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ClasesEntidades
{
    public class Stock
    {
        public int Id_producto { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad de productos debe ser un número positivo.")]
        public int Cantidaddeproductos { get; set; }
        public string Ubicacion { get; set; }

        public Producto Cantidad { get; set; }

    }
}
