using System.ComponentModel.DataAnnotations;

namespace EstanteDigital.Models
{
    public class Bibliotecario : Usuario
    {
        [MaxLength(20)]
        public string RegistroFuncional { get; set; } = string.Empty;
    }
}
