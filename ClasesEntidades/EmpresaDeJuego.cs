using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ClasesEntidades
{
    public class EmpresaDeJuego
    {
        public int Id_empresadejuego { get; set; }
        [Required(ErrorMessage = "El nombre de la empresa de juego es obligatorio.")]
        public String Nombre { get; set; } 
       

    }
}
