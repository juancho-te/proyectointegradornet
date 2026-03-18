using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ClasesEntidades
{
    public class Persona
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Range(10000000, int.MaxValue, ErrorMessage = "DNI muy pequeño")]
        public int Id_persona {  get; set; }
        [MinLength(5,ErrorMessage ="Nombre muuy corto"), MaxLength(10,ErrorMessage ="Nombre muy largo")]
        public String Nombre { get; set; }
        [MinLength(5, ErrorMessage = "Nombre muuy corto"), MaxLength(10, ErrorMessage = "Nombre muy largo")]
        public String Apellido { get; set; }
        [Required(ErrorMessage = "La direccion es obligatoria")]
        public string Direccion {  get; set; }
        
        public string Telefono { get; set; }
        [Required(ErrorMessage = "El email es obligatorio")]
        public string Email { get; set; }
        public DateTime Fechadenacimiento { get; set; }
        public bool Disponible { get; set; }
        public Empleado Empleado { get; set; }
    }
}
