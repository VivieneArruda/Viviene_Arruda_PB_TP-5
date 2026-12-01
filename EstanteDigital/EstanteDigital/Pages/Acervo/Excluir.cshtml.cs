using EstanteDigital.Data;
using EstanteDigital.Models;
using EstanteDigital.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EstanteDigital.Pages.Acervo
{
    public class ExcluirModel : PageModel
    {
        private readonly EstanteDigitalContext _context;
        private readonly BibliotecaService _service;

        public ExcluirModel(EstanteDigitalContext context, BibliotecaService service)
        {
            _context = context;
            _service = service;
        }

        public Livro Livro { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var livro = await _context.Livros
                .Include(l => l.Categoria)
                .Include(l => l.Exemplares)
                .FirstOrDefaultAsync(l => l.Id == id);
            if (livro == null)
            {
                return NotFound();
            }

            Livro = livro;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var resultado = await _service.ExcluirLivroAsync(id);
            if (!resultado.Sucesso)
            {
                TempData["Erro"] = resultado.Mensagem;
                return RedirectToPage(new { id });
            }

            TempData["Mensagem"] = resultado.Mensagem;
            return RedirectToPage("Index");
        }
    }
}
