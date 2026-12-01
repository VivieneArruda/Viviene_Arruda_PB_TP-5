using System.ComponentModel.DataAnnotations;

namespace EstanteDigital.Models
{
    public class Aviso
    {
        public int Id { get; set; }

        public int LeitorId { get; set; }

        public Leitor? Leitor { get; set; }

        [MaxLength(300)]
        public string Mensagem { get; set; } = string.Empty;

        public DateTime DataEnvio { get; set; }
    }
}
