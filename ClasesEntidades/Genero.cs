using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ClasesEntidades
{
    public class Genero
    {
        public int Id_Genero { get; set; }
        [ForeignKey("Id_Juego")]
        public Juego Juego { get; set; }
    }
}
