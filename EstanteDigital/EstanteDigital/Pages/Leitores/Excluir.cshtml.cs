using EstanteDigital.Data;
using EstanteDigital.Models;
using EstanteDigital.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EstanteDigital.Pages.Leitores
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

        public Leitor Leitor { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var leitor = await _context.Leitores.FindAsync(id);
            if (leitor == null)
            {
                return NotFound();
            }

            Leitor = leitor;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var resultado = await _service.ExcluirLeitorAsync(id);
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
