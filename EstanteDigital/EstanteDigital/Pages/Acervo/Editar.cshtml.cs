using EstanteDigital.Data;
using EstanteDigital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EstanteDigital.Pages.Acervo
{
    public class EditarModel : PageModel
    {
        private readonly EstanteDigitalContext _context;

        public EditarModel(EstanteDigitalContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Livro Livro { get; set; } = default!;

        public SelectList Categorias { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var livro = await _context.Livros.FindAsync(id);
            if (livro == null)
            {
                return NotFound();
            }

            Livro = livro;
            await CarregarCategoriasAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var livro = await _context.Livros.FindAsync(id);
            if (livro == null)
            {
                return NotFound();
            }

            if (await TryUpdateModelAsync(livro, "Livro",
                l => l.Titulo, l => l.Autor, l => l.Isbn, l => l.CategoriaId))
            {
                await _context.SaveChangesAsync();
                TempData["Mensagem"] = "Livro atualizado.";
                return RedirectToPage("Detalhes", new { id });
            }

            Livro = livro;
            await CarregarCategoriasAsync();
            return Page();
        }

        private async Task CarregarCategoriasAsync()
        {
            var categorias = await _context.Categorias.OrderBy(c => c.Nome).ToListAsync();
            Categorias = new SelectList(categorias, "Id", "Nome");
        }
    }
}
