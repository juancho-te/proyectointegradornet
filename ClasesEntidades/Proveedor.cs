using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ClasesEntidades
{
    public class Proveedor
    {
        public int Id_proveedor { get; set; }
        public string Nombredefancia { get; set; }
        [Required (ErrorMessage ="los datos bancarios son obligatrios")]
        public string Datosbancarios { get; set; }
        [ForeignKey("Id_persona")]
        public Persona persona { get; set; }
        public bool Disponible { get; set; }

    }
}
