using EstanteDigital.Models;

namespace EstanteDigital.Tests
{
    public class ModelosTests
    {
        [Fact]
        public void Leitor_PodeEmprestar_FalseComMulta()
        {
            var leitor = new Leitor { Nome = "Teste", Email = "teste@empresa.com", Matricula = "MAT-999" };

            leitor.AdicionarMulta(4);

            Assert.False(leitor.PodeEmprestar());
        }

        [Fact]
        public void Leitor_PagarMulta_NaoFicaNegativo()
        {
            var leitor = new Leitor { SaldoMultas = 5 };

            leitor.PagarMulta(8);

            Assert.Equal(0, leitor.SaldoMultas);
        }

        [Fact]
        public void Emprestimo_CalcularDiasAtraso_ContaDiasDepoisDoPrazo()
        {
            var emprestimo = new Emprestimo { DataPrevistaDevolucao = new DateTime(2026, 11, 16) };

            var dias = emprestimo.CalcularDiasAtraso(new DateTime(2026, 11, 20, 15, 30, 0));

            Assert.Equal(4, dias);
        }

        [Fact]
        public void Emprestimo_CalcularDiasAtraso_ZeroNoPrazo()
        {
            var emprestimo = new Emprestimo { DataPrevistaDevolucao = new DateTime(2026, 11, 16) };

            Assert.Equal(0, emprestimo.CalcularDiasAtraso(new DateTime(2026, 11, 16, 18, 0, 0)));
            Assert.Equal(0, emprestimo.CalcularDiasAtraso(new DateTime(2026, 11, 10)));
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(3, 6)]
        [InlineData(10, 20)]
        public void Multa_CalcularValorMulta(int dias, double esperado)
        {
            Assert.Equal(esperado, Multa.CalcularValorMulta(dias, 2.0));
        }

        [Fact]
        public void Exemplar_Devolver_FicaReservadoQuandoTemReserva()
        {
            var exemplar = new Exemplar { CodigoBarras = "EX-1", Situacao = "EMPRESTADO" };

            exemplar.Devolver(true);

            Assert.Equal("RESERVADO", exemplar.Situacao);
        }
    }
}
