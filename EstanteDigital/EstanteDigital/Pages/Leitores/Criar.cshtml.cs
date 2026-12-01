using EstanteDigital.Data;
using EstanteDigital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EstanteDigital.Pages.Leitores
{
    public class CriarModel : PageModel
    {
        private readonly EstanteDigitalContext _context;

        public CriarModel(EstanteDigitalContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Leitor Leitor { get; set; } = new Leitor();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Leitores.Add(Leitor);
            await _context.SaveChangesAsync();
            TempData["Mensagem"] = "Leitor cadastrado.";
            return RedirectToPage("Index");
        }
    }
}
