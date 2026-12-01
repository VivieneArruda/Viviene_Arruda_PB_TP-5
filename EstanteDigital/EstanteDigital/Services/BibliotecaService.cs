using System.Globalization;
using EstanteDigital.Data;
using EstanteDigital.Models;
using Microsoft.EntityFrameworkCore;

namespace EstanteDigital.Services
{
    public class BibliotecaService
    {
        public const int LimiteEmprestimos = 3;
        public const int DiasPrazo = 15;
        public const double TaxaMultaDia = 2.0;

        private readonly EstanteDigitalContext _context;

        public BibliotecaService(EstanteDigitalContext context)
        {
            _context = context;
        }

        public async Task<ResultadoOperacao> SolicitarEmprestimoAsync(int leitorId, int livroId, DateTime data)
        {
            var leitor = await _context.Leitores
                .Include(l => l.Emprestimos)
                .FirstOrDefaultAsync(l => l.Id == leitorId);
            var livro = await _context.Livros
                .Include(l => l.Exemplares)
                .Include(l => l.Reservas)
                .FirstOrDefaultAsync(l => l.Id == livroId);

            if (leitor == null || livro == null)
            {
                return ResultadoOperacao.Erro("Leitor ou livro não encontrado.");
            }

            if (!leitor.PodeEmprestar())
            {
                return ResultadoOperacao.Erro("O leitor tem multa pendente ou está bloqueado.");
            }

            if (leitor.Emprestimos.Any(e => e.EstaAtrasado(data)))
            {
                return ResultadoOperacao.Erro("O leitor tem empréstimo em atraso.");
            }

            if (leitor.Emprestimos.Count(e => e.Situacao == "EM_ANDAMENTO") >= LimiteEmprestimos)
            {
                return ResultadoOperacao.Erro("O leitor já tem 3 empréstimos em andamento.");
            }

            Exemplar? exemplar = null;
            var fila = livro.Reservas
                .Where(r => r.Status == "ATIVA")
                .OrderBy(r => r.PosicaoFila)
                .ToList();
            var exemplarReservado = livro.Exemplares.FirstOrDefault(e => e.Situacao == "RESERVADO");

            if (fila.Count > 0 && fila[0].LeitorId == leitorId && exemplarReservado != null)
            {
                exemplar = exemplarReservado;
                fila[0].AtenderReserva();
                fila.RemoveAt(0);
                RenumerarFila(fila);
            }
            else
            {
                exemplar = livro.GetExemplarLivre();
            }

            if (exemplar == null)
            {
                var erro = ResultadoOperacao.Erro("Todos os exemplares estão emprestados. Você pode entrar na fila de reserva.");
                erro.SemExemplarLivre = true;
                return erro;
            }

            var emprestimo = new Emprestimo
            {
                LeitorId = leitor.Id,
                ExemplarId = exemplar.Id,
                DataRetirada = data,
                DataPrevistaDevolucao = data.AddDays(DiasPrazo),
                Situacao = "EM_ANDAMENTO",
                Renovado = false
            };
            _context.Emprestimos.Add(emprestimo);
            exemplar.Emprestar();

            var mensagem = $"Empréstimo de {livro.Titulo} confirmado. Devolva até {emprestimo.DataPrevistaDevolucao:dd/MM/yyyy}.";
            CriarAviso(leitor.Id, mensagem);

            await _context.SaveChangesAsync();
            return ResultadoOperacao.Ok(mensagem);
        }

        public async Task<ResultadoOperacao> RegistrarDevolucaoAsync(string codigoBarras, DateTime dataDevolucao)
        {
            codigoBarras = (codigoBarras ?? string.Empty).Trim().ToUpper();
            var exemplar = await _context.Exemplares
                .Include(e => e.Livro)
                .ThenInclude(l => l!.Reservas)
                .ThenInclude(r => r.Leitor)
                .FirstOrDefaultAsync(e => e.CodigoBarras == codigoBarras);

            if (exemplar == null)
            {
                return ResultadoOperacao.Erro("Nenhum empréstimo em andamento para este código.");
            }

            var emprestimo = await _context.Emprestimos
                .Include(e => e.Leitor)
                .FirstOrDefaultAsync(e => e.ExemplarId == exemplar.Id && e.Situacao == "EM_ANDAMENTO");

            if (emprestimo == null || emprestimo.Leitor == null)
            {
                return ResultadoOperacao.Erro("Nenhum empréstimo em andamento para este código.");
            }

            var cultura = new CultureInfo("pt-BR");
            var titulo = exemplar.Livro?.Titulo ?? string.Empty;
            var mensagem = "Devolução registrada.";

            int dias = emprestimo.CalcularDiasAtraso(dataDevolucao);
            if (dias > 0)
            {
                var multa = new Multa
                {
                    EmprestimoId = emprestimo.Id,
                    LeitorId = emprestimo.LeitorId,
                    DiasAtraso = dias,
                    Valor = Multa.CalcularValorMulta(dias, TaxaMultaDia),
                    Paga = false
                };
                _context.Multas.Add(multa);
                emprestimo.Leitor.AdicionarMulta(multa.Valor);
                emprestimo.FinalizarEmprestimo(dataDevolucao, "CONCLUIDO_COM_ATRASO");

                var valorTexto = multa.Valor.ToString("N2", cultura);
                CriarAviso(emprestimo.LeitorId, $"Devolução de {titulo} com atraso de {dias} dias. Multa de R$ {valorTexto}.");
                mensagem += $" Atraso de {dias} dias. Multa de R$ {valorTexto}.";
            }
            else
            {
                emprestimo.FinalizarEmprestimo(dataDevolucao, "CONCLUIDO");
            }

            var primeiro = exemplar.Livro?.Reservas
                .Where(r => r.Status == "ATIVA")
                .OrderBy(r => r.PosicaoFila)
                .FirstOrDefault();
            bool temReserva = primeiro != null;
            exemplar.Devolver(temReserva);

            if (primeiro != null)
            {
                CriarAviso(primeiro.LeitorId, $"O livro {titulo} que você reservou está separado para você.");
                mensagem += $" Exemplar separado para {primeiro.Leitor?.Nome}.";
            }

            await _context.SaveChangesAsync();
            return ResultadoOperacao.Ok(mensagem);
        }

        public async Task<ResultadoOperacao> RenovarEmprestimoAsync(int emprestimoId, DateTime hoje)
        {
            var emprestimo = await _context.Emprestimos
                .Include(e => e.Exemplar)
                .ThenInclude(x => x!.Livro)
                .ThenInclude(l => l!.Reservas)
                .FirstOrDefaultAsync(e => e.Id == emprestimoId && e.Situacao == "EM_ANDAMENTO");

            if (emprestimo == null || emprestimo.Exemplar?.Livro == null)
            {
                return ResultadoOperacao.Erro("Empréstimo não encontrado.");
            }

            if (emprestimo.EstaAtrasado(hoje))
            {
                return ResultadoOperacao.Erro("Empréstimo em atraso não pode ser renovado.");
            }

            if (emprestimo.Renovado)
            {
                return ResultadoOperacao.Erro("A renovação já foi usada.");
            }

            var livro = emprestimo.Exemplar.Livro;
            if (livro.Reservas.Any(r => r.Status == "ATIVA"))
            {
                return ResultadoOperacao.Erro("Há leitores na fila de reserva deste livro.");
            }

            emprestimo.DataPrevistaDevolucao = emprestimo.DataPrevistaDevolucao.AddDays(DiasPrazo);
            emprestimo.Renovado = true;

            var mensagem = $"Empréstimo de {livro.Titulo} renovado. Devolva até {emprestimo.DataPrevistaDevolucao:dd/MM/yyyy}.";
            CriarAviso(emprestimo.LeitorId, mensagem);

            await _context.SaveChangesAsync();
            return ResultadoOperacao.Ok(mensagem);
        }

        public async Task<ResultadoOperacao> ReservarLivroAsync(int leitorId, int livroId, DateTime data)
        {
            var leitor = await _context.Leitores
                .Include(l => l.Emprestimos)
                .ThenInclude(e => e.Exemplar)
                .Include(l => l.Reservas)
                .FirstOrDefaultAsync(l => l.Id == leitorId);
            var livro = await _context.Livros
                .Include(l => l.Exemplares)
                .Include(l => l.Reservas)
                .FirstOrDefaultAsync(l => l.Id == livroId);

            if (leitor == null || livro == null)
            {
                return ResultadoOperacao.Erro("Leitor ou livro não encontrado.");
            }

            if (livro.TemExemplarLivre())
            {
                return ResultadoOperacao.Erro("Há exemplar disponível. Faça o empréstimo.");
            }

            if (!leitor.PodeEmprestar())
            {
                return ResultadoOperacao.Erro("O leitor tem multa pendente ou está bloqueado.");
            }

            if (leitor.Reservas.Any(r => r.LivroId == livroId && r.Status == "ATIVA"))
            {
                return ResultadoOperacao.Erro("O leitor já está na fila deste livro.");
            }

            if (leitor.Emprestimos.Any(e => e.Situacao == "EM_ANDAMENTO" && e.Exemplar != null && e.Exemplar.LivroId == livroId))
            {
                return ResultadoOperacao.Erro("O leitor já está com este livro.");
            }

            int posicao = livro.Reservas.Count(r => r.Status == "ATIVA") + 1;
            var reserva = new Reserva
            {
                LeitorId = leitorId,
                LivroId = livroId,
                DataReserva = data,
                PosicaoFila = posicao,
                Status = "ATIVA"
            };
            _context.Reservas.Add(reserva);

            var mensagem = $"Reserva feita. Sua posição na fila é {posicao}.";
            CriarAviso(leitorId, $"Reserva do livro {livro.Titulo} feita. Sua posição na fila é {posicao}.");

            await _context.SaveChangesAsync();
            return ResultadoOperacao.Ok(mensagem);
        }

        public async Task<ResultadoOperacao> CancelarReservaAsync(int reservaId)
        {
            var reserva = await _context.Reservas
                .Include(r => r.Livro)
                .ThenInclude(l => l!.Reservas)
                .Include(r => r.Livro)
                .ThenInclude(l => l!.Exemplares)
                .FirstOrDefaultAsync(r => r.Id == reservaId);

            if (reserva == null || reserva.Livro == null || reserva.Status != "ATIVA")
            {
                return ResultadoOperacao.Erro("Reserva não encontrada.");
            }

            reserva.CancelarReserva();

            var fila = reserva.Livro.Reservas
                .Where(r => r.Status == "ATIVA")
                .OrderBy(r => r.PosicaoFila)
                .ToList();
            RenumerarFila(fila);

            if (fila.Count == 0)
            {
                foreach (var exemplar in reserva.Livro.Exemplares.Where(e => e.Situacao == "RESERVADO"))
                {
                    exemplar.Devolver(false);
                }
            }

            CriarAviso(reserva.LeitorId, $"Sua reserva do livro {reserva.Livro.Titulo} foi cancelada.");

            await _context.SaveChangesAsync();
            return ResultadoOperacao.Ok("Reserva cancelada.");
        }

        public async Task<ResultadoOperacao> PagarMultaAsync(int multaId)
        {
            var multa = await _context.Multas
                .Include(m => m.Leitor)
                .FirstOrDefaultAsync(m => m.Id == multaId);

            if (multa == null || multa.Leitor == null)
            {
                return ResultadoOperacao.Erro("Multa não encontrada.");
            }

            if (multa.Paga)
            {
                return ResultadoOperacao.Erro("Multa já paga.");
            }

            multa.EfetuarPagamento();
            multa.Leitor.PagarMulta(multa.Valor);

            var mensagem = $"Pagamento da multa de R$ {multa.Valor.ToString("N2", new CultureInfo("pt-BR"))} registrado.";
            CriarAviso(multa.LeitorId, mensagem);

            await _context.SaveChangesAsync();
            return ResultadoOperacao.Ok(mensagem);
        }

        public async Task<ResultadoOperacao> ExcluirLivroAsync(int livroId)
        {
            var livro = await _context.Livros
                .Include(l => l.Exemplares)
                .ThenInclude(e => e.Emprestimos)
                .Include(l => l.Reservas)
                .FirstOrDefaultAsync(l => l.Id == livroId);

            if (livro == null)
            {
                return ResultadoOperacao.Erro("Livro não encontrado.");
            }

            if (livro.Reservas.Count > 0 || livro.Exemplares.Any(e => e.Emprestimos.Count > 0))
            {
                return ResultadoOperacao.Erro("Não é possível excluir um livro com histórico.");
            }

            _context.Exemplares.RemoveRange(livro.Exemplares);
            _context.Livros.Remove(livro);

            await _context.SaveChangesAsync();
            return ResultadoOperacao.Ok("Livro excluído.");
        }

        public async Task<ResultadoOperacao> ExcluirLeitorAsync(int leitorId)
        {
            var leitor = await _context.Leitores
                .Include(l => l.Emprestimos)
                .Include(l => l.Reservas)
                .Include(l => l.Avisos)
                .FirstOrDefaultAsync(l => l.Id == leitorId);

            if (leitor == null)
            {
                return ResultadoOperacao.Erro("Leitor não encontrado.");
            }

            if (leitor.Emprestimos.Count > 0 || leitor.Reservas.Count > 0)
            {
                return ResultadoOperacao.Erro("Não é possível excluir um leitor com histórico.");
            }

            _context.Avisos.RemoveRange(leitor.Avisos);
            _context.Leitores.Remove(leitor);

            await _context.SaveChangesAsync();
            return ResultadoOperacao.Ok("Leitor excluído.");
        }

        public async Task<List<ItemRelatorio>> GerarRelatorioAsync(DateTime hoje)
        {
            var categorias = await _context.Categorias.OrderBy(c => c.Nome).ToListAsync();
            var livros = await _context.Livros.ToListAsync();
            var exemplares = await _context.Exemplares.ToListAsync();
            var emprestimos = await _context.Emprestimos.ToListAsync();
            var reservas = await _context.Reservas.ToListAsync();
            var multas = await _context.Multas.ToListAsync();

            var itens = new List<ItemRelatorio>();
            foreach (var categoria in categorias)
            {
                var idsLivros = livros.Where(l => l.CategoriaId == categoria.Id).Select(l => l.Id).ToList();
                var exemplaresCategoria = exemplares.Where(e => idsLivros.Contains(e.LivroId)).ToList();
                var idsExemplares = exemplaresCategoria.Select(e => e.Id).ToList();
                var emprestimosCategoria = emprestimos.Where(e => idsExemplares.Contains(e.ExemplarId)).ToList();
                var idsEmprestimos = emprestimosCategoria.Select(e => e.Id).ToList();

                itens.Add(new ItemRelatorio
                {
                    Categoria = categoria.Nome,
                    Disponiveis = exemplaresCategoria.Count(e => e.Situacao == "DISPONIVEL"),
                    Emprestados = exemplaresCategoria.Count(e => e.Situacao == "EMPRESTADO"),
                    EmAtraso = emprestimosCategoria.Count(e => e.EstaAtrasado(hoje)),
                    ReservasAtivas = reservas.Count(r => idsLivros.Contains(r.LivroId) && r.Status == "ATIVA"),
                    MultasPendentes = multas.Where(m => !m.Paga && idsEmprestimos.Contains(m.EmprestimoId)).Sum(m => m.Valor)
                });
            }

            return itens;
        }

        public async Task<List<(string Titulo, int Quantidade)>> MaisEmprestadosAsync()
        {
            var livros = await _context.Livros.ToListAsync();
            var exemplares = await _context.Exemplares.ToListAsync();
            var emprestimos = await _context.Emprestimos.ToListAsync();

            return livros
                .Select(l => (
                    Titulo: l.Titulo,
                    Quantidade: emprestimos.Count(e => exemplares.Any(x => x.Id == e.ExemplarId && x.LivroId == l.Id))))
                .Where(i => i.Quantidade > 0)
                .OrderByDescending(i => i.Quantidade)
                .ThenBy(i => i.Titulo)
                .Take(5)
                .ToList();
        }

        public async Task<ResultadoOperacao> AdicionarExemplarAsync(int livroId, string? codigoBarras)
        {
            if (string.IsNullOrWhiteSpace(codigoBarras))
            {
                return ResultadoOperacao.Erro("Informe o código de barras.");
            }

            var codigo = codigoBarras.Trim().ToUpper();
            if (codigo.Length > 20)
            {
                return ResultadoOperacao.Erro("O código de barras deve ter no máximo 20 caracteres.");
            }

            if (!await _context.Livros.AnyAsync(l => l.Id == livroId))
            {
                return ResultadoOperacao.Erro("Livro não encontrado.");
            }

            if (await _context.Exemplares.AnyAsync(e => e.CodigoBarras == codigo))
            {
                return ResultadoOperacao.Erro("Já existe um exemplar com este código de barras.");
            }

            _context.Exemplares.Add(new Exemplar
            {
                LivroId = livroId,
                CodigoBarras = codigo,
                Situacao = "DISPONIVEL"
            });

            await _context.SaveChangesAsync();
            return ResultadoOperacao.Ok($"Exemplar {codigo} adicionado.");
        }

        public async Task<ResumoBalcao> GerarResumoAsync(DateTime hoje)
        {
            var emprestimos = await _context.Emprestimos
                .Where(e => e.Situacao == "EM_ANDAMENTO")
                .ToListAsync();

            return new ResumoBalcao
            {
                Livros = await _context.Livros.CountAsync(),
                ExemplaresDisponiveis = await _context.Exemplares.CountAsync(e => e.Situacao == "DISPONIVEL"),
                EmprestimosEmAndamento = emprestimos.Count,
                EmprestimosEmAtraso = emprestimos.Count(e => e.EstaAtrasado(hoje))
            };
        }

        public async Task<List<Emprestimo>> ListarEmprestimosAsync(string? filtro, DateTime hoje)
        {
            var emprestimos = await _context.Emprestimos
                .Include(e => e.Leitor)
                .Include(e => e.Exemplar)
                .ThenInclude(x => x!.Livro)
                .OrderByDescending(e => e.DataRetirada)
                .ThenByDescending(e => e.Id)
                .ToListAsync();

            if (filtro == "andamento")
            {
                return emprestimos.Where(e => e.Situacao == "EM_ANDAMENTO").ToList();
            }

            if (filtro == "atraso")
            {
                return emprestimos.Where(e => e.EstaAtrasado(hoje)).ToList();
            }

            if (filtro == "concluidos")
            {
                return emprestimos.Where(e => e.Situacao != "EM_ANDAMENTO").ToList();
            }

            return emprestimos;
        }

        public async Task<List<Emprestimo>> ListarEmprestadosAsync()
        {
            return await _context.Emprestimos
                .Include(e => e.Leitor)
                .Include(e => e.Exemplar)
                .ThenInclude(x => x!.Livro)
                .Where(e => e.Situacao == "EM_ANDAMENTO")
                .OrderBy(e => e.DataPrevistaDevolucao)
                .ToListAsync();
        }

        public async Task<List<Reserva>> ListarReservasAtivasAsync()
        {
            return await _context.Reservas
                .Include(r => r.Leitor)
                .Include(r => r.Livro)
                .Where(r => r.Status == "ATIVA")
                .OrderBy(r => r.Livro!.Titulo)
                .ThenBy(r => r.PosicaoFila)
                .ToListAsync();
        }

        public async Task<List<Multa>> ListarMultasAsync()
        {
            return await _context.Multas
                .Include(m => m.Leitor)
                .Include(m => m.Emprestimo)
                .ThenInclude(e => e!.Exemplar)
                .ThenInclude(x => x!.Livro)
                .OrderBy(m => m.Paga)
                .ThenByDescending(m => m.Id)
                .ToListAsync();
        }

        private void RenumerarFila(List<Reserva> fila)
        {
            for (int i = 0; i < fila.Count; i++)
            {
                fila[i].AtualizarPosicao(i + 1);
            }
        }

        private void CriarAviso(int leitorId, string mensagem)
        {
            _context.Avisos.Add(new Aviso
            {
                LeitorId = leitorId,
                Mensagem = mensagem,
                DataEnvio = DateTime.Now
            });
        }
    }
}
