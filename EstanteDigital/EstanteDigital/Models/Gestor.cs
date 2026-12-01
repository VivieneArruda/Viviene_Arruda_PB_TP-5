using System.ComponentModel.DataAnnotations;

namespace EstanteDigital.Models
{
    public class Gestor : Usuario
    {
        [MaxLength(50)]
        public string Area { get; set; } = string.Empty;
    }
}
