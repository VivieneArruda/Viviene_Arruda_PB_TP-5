using EstanteDigital.Data;
using EstanteDigital.Models;
using EstanteDigital.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EstanteDigital.Pages.Acervo
{
    public class DetalhesModel : PageModel
    {
        private readonly EstanteDigitalContext _context;
        private readonly BibliotecaService _service;

        public DetalhesModel(EstanteDigitalContext context, BibliotecaService service)
        {
            _context = context;
            _service = service;
        }

        public Livro Livro { get; set; } = default!;

        public List<Reserva> Fila { get; set; } = new List<Reserva>();

        public SelectList Leitores { get; set; } = default!;

        [BindProperty]
        public int LeitorId { get; set; }

        [BindProperty]
        public string? CodigoBarras { get; set; }

        public bool SemExemplarLivre { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            if (!await CarregarAsync(id))
            {
                return NotFound();
            }

            if (TempData["SemExemplarLivre"] is bool sem && sem)
            {
                SemExemplarLivre = true;
            }

            if (TempData["LeitorId"] is int leitorId)
            {
                LeitorId = leitorId;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostEmprestarAsync(int id)
        {
            var resultado = await _service.SolicitarEmprestimoAsync(LeitorId, id, DateTime.Today);
            GuardarResultado(resultado);
            if (resultado.SemExemplarLivre)
            {
                TempData["SemExemplarLivre"] = true;
                TempData["LeitorId"] = LeitorId;
            }
            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostReservarAsync(int id)
        {
            var resultado = await _service.ReservarLivroAsync(LeitorId, id, DateTime.Today);
            GuardarResultado(resultado);
            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostAdicionarExemplarAsync(int id)
        {
            var resultado = await _service.AdicionarExemplarAsync(id, CodigoBarras);
            GuardarResultado(resultado);
            return RedirectToPage(new { id });
        }

        private void GuardarResultado(ResultadoOperacao resultado)
        {
            if (resultado.Sucesso)
            {
                TempData["Mensagem"] = resultado.Mensagem;
            }
            else
            {
                TempData["Erro"] = resultado.Mensagem;
            }
        }

        private async Task<bool> CarregarAsync(int id)
        {
            var livro = await _context.Livros
                .Include(l => l.Categoria)
                .Include(l => l.Exemplares)
                .Include(l => l.Reservas)
                .ThenInclude(r => r.Leitor)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (livro == null)
            {
                return false;
            }

            Livro = livro;
            Fila = livro.Reservas
                .Where(r => r.Status == "ATIVA")
                .OrderBy(r => r.PosicaoFila)
                .ToList();

            var leitores = await _context.Leitores.OrderBy(l => l.Nome).ToListAsync();
            Leitores = new SelectList(leitores, "Id", "Nome");
            return true;
        }
    }
}
