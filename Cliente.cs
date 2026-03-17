using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libreria.modelo
{
    public class Cliente
    {
        [Key] public string Id { get; set; }
        public string Nombre_Cliente { get; set; }
        public string Apellido_Cliente { get; set; }
        public string Correo_Cliente { get; set; }
        public string Nombre_Usuario { get; set; }
        public string Contraseña_Cliente { get; set; }
    }
}
