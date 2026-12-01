using EstanteDigital.Data;
using EstanteDigital.Services;
using Microsoft.EntityFrameworkCore;

namespace EstanteDigital.Tests
{
    public class BibliotecaServiceTests
    {
        private const int Ana = 1;
        private const int Bruno = 2;
        private const int Carla = 3;
        private const int Diego = 4;
        private const int CodigoLimpo = 1;
        private const int JavaEfetivo = 2;
        private const int PadroesDeProjeto = 3;
        private const int Scrum = 4;
        private const int PequenoPrincipe = 5;

        private static readonly DateTime Hoje = new DateTime(2026, 12, 5);
        private static readonly DateTime NoPrazo = new DateTime(2026, 11, 10);

        private static (EstanteDigitalContext, BibliotecaService) Criar()
        {
            var context = TesteHelper.CriarContexto();
            return (context, new BibliotecaService(context));
        }

        [Fact]
        public async Task Solicitar_ComExemplarLivre_CriaEmprestimoCom15Dias()
        {
            var (context, service) = Criar();

            var resultado = await service.SolicitarEmprestimoAsync(Ana, CodigoLimpo, Hoje);

            Assert.True(resultado.Sucesso);
            var emprestimo = await context.Emprestimos.Include(e => e.Exemplar).SingleAsync(e => e.LeitorId == Ana);
            Assert.Equal(new DateTime(2026, 12, 20), emprestimo.DataPrevistaDevolucao);
            Assert.Equal("EM_ANDAMENTO", emprestimo.Situacao);
            Assert.Equal("EMPRESTADO", emprestimo.Exemplar!.Situacao);
        }

        [Fact]
        public async Task Solicitar_SemExemplar_RetornaSemExemplarLivre()
        {
            var (_, service) = Criar();

            var resultado = await service.SolicitarEmprestimoAsync(Carla, JavaEfetivo, Hoje);

            Assert.False(resultado.Sucesso);
            Assert.True(resultado.SemExemplarLivre);
        }

        [Fact]
        public async Task Solicitar_LeitorComAtraso_RetornaErro()
        {
            var (_, service) = Criar();

            var resultado = await service.SolicitarEmprestimoAsync(Bruno, CodigoLimpo, Hoje);

            Assert.False(resultado.Sucesso);
            Assert.Equal("O leitor tem empréstimo em atraso.", resultado.Mensagem);
        }

        [Fact]
        public async Task Solicitar_AcimaDoLimite_RetornaErro()
        {
            var (_, service) = Criar();
            await service.SolicitarEmprestimoAsync(Ana, CodigoLimpo, Hoje);
            await service.SolicitarEmprestimoAsync(Ana, PadroesDeProjeto, Hoje);
            await service.SolicitarEmprestimoAsync(Ana, Scrum, Hoje);

            var resultado = await service.SolicitarEmprestimoAsync(Ana, PequenoPrincipe, Hoje);

            Assert.False(resultado.Sucesso);
            Assert.Equal("O leitor já tem 3 empréstimos em andamento.", resultado.Mensagem);
        }

        [Fact]
        public async Task Solicitar_LeitorComMulta_RetornaErro()
        {
            var (context, service) = Criar();
            var ana = await context.Leitores.FindAsync(Ana);
            ana!.AdicionarMulta(6);
            await context.SaveChangesAsync();

            var resultado = await service.SolicitarEmprestimoAsync(Ana, CodigoLimpo, Hoje);

            Assert.False(resultado.Sucesso);
            Assert.Equal("O leitor tem multa pendente ou está bloqueado.", resultado.Mensagem);
        }

        [Fact]
        public async Task Reservar_SemExemplar_EntraNaPosicaoUm()
        {
            var (context, service) = Criar();

            var resultado = await service.ReservarLivroAsync(Carla, JavaEfetivo, Hoje);

            Assert.True(resultado.Sucesso);
            Assert.Equal("Reserva feita. Sua posição na fila é 1.", resultado.Mensagem);
            var reserva = await context.Reservas.SingleAsync();
            Assert.Equal(1, reserva.PosicaoFila);
            Assert.Equal("ATIVA", reserva.Status);
        }

        [Fact]
        public async Task Reservar_ComExemplarDisponivel_RetornaErro()
        {
            var (_, service) = Criar();

            var resultado = await service.ReservarLivroAsync(Carla, CodigoLimpo, Hoje);

            Assert.False(resultado.Sucesso);
            Assert.Equal("Há exemplar disponível. Faça o empréstimo.", resultado.Mensagem);
        }

        [Fact]
        public async Task Reservar_Duplicada_RetornaErro()
        {
            var (_, service) = Criar();
            await service.ReservarLivroAsync(Carla, JavaEfetivo, Hoje);

            var resultado = await service.ReservarLivroAsync(Carla, JavaEfetivo, Hoje);

            Assert.False(resultado.Sucesso);
            Assert.Equal("O leitor já está na fila deste livro.", resultado.Mensagem);
        }

        [Fact]
        public async Task Devolver_ComAtraso_GeraMultaEAtualizaSaldo()
        {
            var (context, service) = Criar();

            var resultado = await service.RegistrarDevolucaoAsync("EX-TEC-003", new DateTime(2026, 11, 20));

            Assert.True(resultado.Sucesso);
            var multa = await context.Multas.SingleAsync();
            Assert.Equal(4, multa.DiasAtraso);
            Assert.Equal(8, multa.Valor);
            Assert.False(multa.Paga);
            var bruno = await context.Leitores.FindAsync(Bruno);
            Assert.Equal(8, bruno!.SaldoMultas);
            var emprestimo = await context.Emprestimos.FindAsync(1);
            Assert.Equal("CONCLUIDO_COM_ATRASO", emprestimo!.Situacao);
            Assert.Equal(new DateTime(2026, 11, 20), emprestimo.DataDevolucao);
        }

        [Fact]
        public async Task Devolver_NoPrazo_NaoGeraMulta()
        {
            var (context, service) = Criar();

            var resultado = await service.RegistrarDevolucaoAsync("EX-TEC-003", NoPrazo);

            Assert.True(resultado.Sucesso);
            Assert.Empty(context.Multas);
            var emprestimo = await context.Emprestimos.Include(e => e.Exemplar).SingleAsync(e => e.Id == 1);
            Assert.Equal("CONCLUIDO", emprestimo.Situacao);
            Assert.Equal("DISPONIVEL", emprestimo.Exemplar!.Situacao);
        }

        [Fact]
        public async Task Devolver_ComReserva_ExemplarFicaReservado()
        {
            var (context, service) = Criar();
            await service.ReservarLivroAsync(Carla, JavaEfetivo, NoPrazo);

            var resultado = await service.RegistrarDevolucaoAsync("EX-TEC-003", NoPrazo);

            Assert.True(resultado.Sucesso);
            var exemplar = await context.Exemplares.SingleAsync(e => e.CodigoBarras == "EX-TEC-003");
            Assert.Equal("RESERVADO", exemplar.Situacao);
            Assert.Contains("Carla Mendes", resultado.Mensagem);
        }

        [Fact]
        public async Task Solicitar_PrimeiroDaFila_RecebeExemplarReservadoEReservaAtendida()
        {
            var (context, service) = Criar();
            await service.ReservarLivroAsync(Carla, JavaEfetivo, NoPrazo);
            await service.ReservarLivroAsync(Diego, JavaEfetivo, NoPrazo);
            await service.RegistrarDevolucaoAsync("EX-TEC-003", NoPrazo);

            var resultadoDiego = await service.SolicitarEmprestimoAsync(Diego, JavaEfetivo, NoPrazo);
            var resultadoCarla = await service.SolicitarEmprestimoAsync(Carla, JavaEfetivo, NoPrazo);

            Assert.False(resultadoDiego.Sucesso);
            Assert.True(resultadoCarla.Sucesso);
            var reservaCarla = await context.Reservas.SingleAsync(r => r.LeitorId == Carla);
            var reservaDiego = await context.Reservas.SingleAsync(r => r.LeitorId == Diego);
            Assert.Equal("ATENDIDA", reservaCarla.Status);
            Assert.Equal("ATIVA", reservaDiego.Status);
            Assert.Equal(1, reservaDiego.PosicaoFila);
            var exemplar = await context.Exemplares.SingleAsync(e => e.CodigoBarras == "EX-TEC-003");
            Assert.Equal("EMPRESTADO", exemplar.Situacao);
        }

        [Fact]
        public async Task CancelarReserva_RenumeraFila()
        {
            var (context, service) = Criar();
            await service.ReservarLivroAsync(Carla, JavaEfetivo, Hoje);
            await service.ReservarLivroAsync(Diego, JavaEfetivo, Hoje);
            await service.ReservarLivroAsync(Ana, JavaEfetivo, Hoje);
            var reservaCarla = await context.Reservas.SingleAsync(r => r.LeitorId == Carla);

            var resultado = await service.CancelarReservaAsync(reservaCarla.Id);

            Assert.True(resultado.Sucesso);
            Assert.Equal("CANCELADA", reservaCarla.Status);
            Assert.Equal(1, (await context.Reservas.SingleAsync(r => r.LeitorId == Diego)).PosicaoFila);
            Assert.Equal(2, (await context.Reservas.SingleAsync(r => r.LeitorId == Ana)).PosicaoFila);
        }

        [Fact]
        public async Task Renovar_UmaVez_Soma15Dias()
        {
            var (context, service) = Criar();

            var resultado = await service.RenovarEmprestimoAsync(1, NoPrazo);

            Assert.True(resultado.Sucesso);
            var emprestimo = await context.Emprestimos.FindAsync(1);
            Assert.Equal(new DateTime(2026, 12, 1), emprestimo!.DataPrevistaDevolucao);
            Assert.True(emprestimo.Renovado);
        }

        [Fact]
        public async Task Renovar_DuasVezes_RetornaErro()
        {
            var (_, service) = Criar();
            await service.RenovarEmprestimoAsync(1, NoPrazo);

            var resultado = await service.RenovarEmprestimoAsync(1, NoPrazo);

            Assert.False(resultado.Sucesso);
            Assert.Equal("A renovação já foi usada.", resultado.Mensagem);
        }

        [Fact]
        public async Task Renovar_ComReservaAtiva_RetornaErro()
        {
            var (_, service) = Criar();
            await service.ReservarLivroAsync(Carla, JavaEfetivo, NoPrazo);

            var resultado = await service.RenovarEmprestimoAsync(1, NoPrazo);

            Assert.False(resultado.Sucesso);
            Assert.Equal("Há leitores na fila de reserva deste livro.", resultado.Mensagem);
        }

        [Fact]
        public async Task PagarMulta_ZeraSaldoEPermiteEmprestar()
        {
            var (context, service) = Criar();
            await service.RegistrarDevolucaoAsync("EX-TEC-003", new DateTime(2026, 11, 20));
            var multa = await context.Multas.SingleAsync();

            var resultado = await service.PagarMultaAsync(multa.Id);

            Assert.True(resultado.Sucesso);
            Assert.True(multa.Paga);
            var bruno = await context.Leitores.FindAsync(Bruno);
            Assert.Equal(0, bruno!.SaldoMultas);
            Assert.True(bruno.PodeEmprestar());
            var emprestimo = await service.SolicitarEmprestimoAsync(Bruno, CodigoLimpo, Hoje);
            Assert.True(emprestimo.Sucesso);
        }

        [Fact]
        public async Task ExcluirLivro_ComHistorico_RetornaErro()
        {
            var (context, service) = Criar();

            var resultado = await service.ExcluirLivroAsync(JavaEfetivo);

            Assert.False(resultado.Sucesso);
            Assert.Equal("Não é possível excluir um livro com histórico.", resultado.Mensagem);
            Assert.NotNull(await context.Livros.FindAsync(JavaEfetivo));
        }

        [Fact]
        public async Task Relatorio_ContaEmAtrasoPorCategoria()
        {
            var (_, service) = Criar();

            var relatorio = await service.GerarRelatorioAsync(Hoje);

            var tecnologia = relatorio.Single(i => i.Categoria == "Tecnologia");
            Assert.Equal(1, tecnologia.EmAtraso);
            Assert.Equal(1, tecnologia.Emprestados);
            Assert.Equal(3, tecnologia.Disponiveis);
            Assert.Equal(0, relatorio.Single(i => i.Categoria == "Gestão").EmAtraso);
            Assert.Equal(0, relatorio.Single(i => i.Categoria == "Literatura").EmAtraso);
        }

        [Fact]
        public async Task Avisos_DevolucaoComAtraso_CriaAviso()
        {
            var (context, service) = Criar();

            await service.RegistrarDevolucaoAsync("EX-TEC-003", new DateTime(2026, 11, 20));

            var avisos = await context.Avisos.Where(a => a.LeitorId == Bruno).ToListAsync();
            Assert.Contains(avisos, a => a.Mensagem.Contains("Multa de R$ 8,00"));
        }
    }
}
