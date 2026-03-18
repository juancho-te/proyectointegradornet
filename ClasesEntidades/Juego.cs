using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ClasesEntidades
{
    public class Juego
    {
        public int Id_Juego { get; set; }
                
        [MinLength (10, ErrorMessage = "Minimo 5 carcteres"), MaxLength(40, ErrorMessage ="Maximo 40 caracteres")]
        public String Nombre { get; set; }
        public String Tipo { get; set; }
        [ForeignKey("Id_EmpresaDeJuego")]
        public EmpresaDeJuego EmpresaDeJuego { get; set; }



    }
}
