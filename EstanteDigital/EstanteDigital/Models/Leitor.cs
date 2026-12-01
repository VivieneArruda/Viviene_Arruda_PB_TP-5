using System.ComponentModel.DataAnnotations;

namespace EstanteDigital.Models
{
    public class Leitor : Usuario
    {
        [Required]
        [MaxLength(20)]
        public string Matricula { get; set; } = string.Empty;

        public bool Bloqueado { get; set; }

        public double SaldoMultas { get; set; }

        public List<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();

        public List<Reserva> Reservas { get; set; } = new List<Reserva>();

        public List<Aviso> Avisos { get; set; } = new List<Aviso>();

        public bool PodeEmprestar()
        {
            return !Bloqueado && SaldoMultas == 0;
        }

        public void AdicionarMulta(double valor)
        {
            SaldoMultas += valor;
        }

        public void PagarMulta(double valor)
        {
            SaldoMultas -= valor;
            if (SaldoMultas < 0)
            {
                SaldoMultas = 0;
            }
        }
    }
}
