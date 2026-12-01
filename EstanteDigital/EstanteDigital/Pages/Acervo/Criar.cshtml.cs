using EstanteDigital.Data;
using EstanteDigital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EstanteDigital.Pages.Acervo
{
    public class CriarModel : PageModel
    {
        private readonly EstanteDigitalContext _context;

        public CriarModel(EstanteDigitalContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Livro Livro { get; set; } = new Livro();

        public SelectList Categorias { get; set; } = default!;

        public async Task OnGetAsync()
        {
            await CarregarCategoriasAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await CarregarCategoriasAsync();
                return Page();
            }

            _context.Livros.Add(Livro);
            await _context.SaveChangesAsync();
            TempData["Mensagem"] = "Livro cadastrado.";
            return RedirectToPage("Detalhes", new { id = Livro.Id });
        }

        private async Task CarregarCategoriasAsync()
        {
            var categorias = await _context.Categorias.OrderBy(c => c.Nome).ToListAsync();
            Categorias = new SelectList(categorias, "Id", "Nome");
        }
    }
}
