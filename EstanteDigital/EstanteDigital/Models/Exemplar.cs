using System.ComponentModel.DataAnnotations;

namespace EstanteDigital.Models
{
    public class Exemplar
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string CodigoBarras { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Situacao { get; set; } = "DISPONIVEL";

        public int LivroId { get; set; }

        public Livro? Livro { get; set; }

        public List<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();

        public void Emprestar()
        {
            Situacao = "EMPRESTADO";
        }

        public void Devolver(bool temReserva)
        {
            Situacao = temReserva ? "RESERVADO" : "DISPONIVEL";
        }
    }
}
