using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ClasesEntidades
{
    public class Cliente
    {
        public int Id_cliente { get; set; }
        
        [ForeignKey("Id_persona")]
        public Persona Persona { get; set; }
        public bool Disponible { get; set; }

    }
}
