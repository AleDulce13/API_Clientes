using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models
{
    public class Cliente
    {
        public string Clave { get; set; } = "";
        public string Nombre { get; set; } = "";
        public int Edad { get; set; }
        public DateTime FechaNacimiento { get; set; }
    }
}
