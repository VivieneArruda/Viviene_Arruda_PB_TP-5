using EstanteDigital.Data;
using EstanteDigital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EstanteDigital.Pages.Leitores
{
    public class EditarModel : PageModel
    {
        private readonly EstanteDigitalContext _context;

        public EditarModel(EstanteDigitalContext context)
        {
            _context = context;
        }

        [BindProperty]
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
            var leitor = await _context.Leitores.FindAsync(id);
            if (leitor == null)
            {
                return NotFound();
            }

            if (await TryUpdateModelAsync(leitor, "Leitor",
                l => l.Nome, l => l.Email, l => l.Matricula, l => l.Bloqueado))
            {
                await _context.SaveChangesAsync();
                TempData["Mensagem"] = "Leitor atualizado.";
                return RedirectToPage("Index");
            }

            Leitor = leitor;
            return Page();
        }
    }
}
