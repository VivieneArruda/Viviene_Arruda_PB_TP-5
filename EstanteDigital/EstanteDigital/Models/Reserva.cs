using System.ComponentModel.DataAnnotations;

namespace EstanteDigital.Models
{
    public class Reserva
    {
        public int Id { get; set; }

        public int LeitorId { get; set; }

        public Leitor? Leitor { get; set; }

        public int LivroId { get; set; }

        public Livro? Livro { get; set; }

        public DateTime DataReserva { get; set; }

        public int PosicaoFila { get; set; }

        [MaxLength(20)]
        public string Status { get; set; } = "ATIVA";

        public void CancelarReserva()
        {
            Status = "CANCELADA";
        }

        public void AtenderReserva()
        {
            Status = "ATENDIDA";
        }

        public void AtualizarPosicao(int novaPosicao)
        {
            PosicaoFila = novaPosicao;
        }
    }
}
