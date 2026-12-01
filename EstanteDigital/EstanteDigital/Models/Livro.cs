using System.ComponentModel.DataAnnotations;

namespace EstanteDigital.Models
{
    public class Livro
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Autor { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Isbn { get; set; }

        public int CategoriaId { get; set; }

        public Categoria? Categoria { get; set; }

        public List<Exemplar> Exemplares { get; set; } = new List<Exemplar>();

        public List<Reserva> Reservas { get; set; } = new List<Reserva>();

        public bool TemExemplarLivre()
        {
            return Exemplares.Any(e => e.Situacao == "DISPONIVEL");
        }

        public Exemplar? GetExemplarLivre()
        {
            return Exemplares.FirstOrDefault(e => e.Situacao == "DISPONIVEL");
        }
    }
}
