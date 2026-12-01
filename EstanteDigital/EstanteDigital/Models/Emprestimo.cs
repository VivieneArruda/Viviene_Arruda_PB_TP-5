using System.ComponentModel.DataAnnotations;

namespace EstanteDigital.Models
{
    public class Emprestimo
    {
        public int Id { get; set; }

        public int LeitorId { get; set; }

        public Leitor? Leitor { get; set; }

        public int ExemplarId { get; set; }

        public Exemplar? Exemplar { get; set; }

        public DateTime DataRetirada { get; set; }

        public DateTime DataPrevistaDevolucao { get; set; }

        public DateTime? DataDevolucao { get; set; }

        [MaxLength(30)]
        public string Situacao { get; set; } = "EM_ANDAMENTO";

        public bool Renovado { get; set; }

        public Multa? Multa { get; set; }

        public int CalcularDiasAtraso(DateTime dataAtual)
        {
            int dias = (dataAtual.Date - DataPrevistaDevolucao.Date).Days;
            return dias > 0 ? dias : 0;
        }

        public void FinalizarEmprestimo(DateTime dataDevolucao, string situacao)
        {
            DataDevolucao = dataDevolucao;
            Situacao = situacao;
        }

        public bool EstaAtrasado(DateTime hoje)
        {
            return Situacao == "EM_ANDAMENTO" && DataPrevistaDevolucao.Date < hoje.Date;
        }
    }
}
