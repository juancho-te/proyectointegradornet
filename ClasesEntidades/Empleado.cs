using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ClasesEntidades
{
    public class Empleado
    {
        public int Id_empleado { get; set; }
        [Required]
        public DateTime Fechadeingreso { get; set; }
        public string Tipodeempleado { get; set; }
       
        [Range(1.0, 100.0, ErrorMessage = "El sueldo por hora debe ser un número positivo")]
        public double Sueldoporhora { get; set; }
        [ForeignKey("Id_persona")]
        public Persona Persona { get; set; }
        public bool disponible { get; set; }
         

    }
}
