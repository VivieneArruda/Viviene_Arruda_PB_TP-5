using System.ComponentModel.DataAnnotations;

namespace EstanteDigital.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Nome { get; set; } = string.Empty;

        public List<Livro> Livros { get; set; } = new List<Livro>();
    }
}
