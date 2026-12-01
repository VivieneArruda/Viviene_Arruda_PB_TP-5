namespace EstanteDigital.Models
{
    public class Multa
    {
        public int Id { get; set; }

        public int EmprestimoId { get; set; }

        public Emprestimo? Emprestimo { get; set; }

        public int LeitorId { get; set; }

        public Leitor? Leitor { get; set; }

        public int DiasAtraso { get; set; }

        public double Valor { get; set; }

        public bool Paga { get; set; }

        public static double CalcularValorMulta(int diasAtraso, double taxaDiaria)
        {
            if (diasAtraso <= 0)
            {
                return 0;
            }
            return diasAtraso * taxaDiaria;
        }

        public void EfetuarPagamento()
        {
            Paga = true;
        }
    }
}
