using EstanteDigital.Data;
using EstanteDigital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EstanteDigital.Pages.Acervo
{
    public class IndexModel : PageModel
    {
        private readonly EstanteDigitalContext _context;

        public IndexModel(EstanteDigitalContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public string? Busca { get; set; }

        public List<Livro> Livros { get; set; } = new List<Livro>();

        public async Task OnGetAsync()
        {
            var consulta = _context.Livros
                .Include(l => l.Categoria)
                .Include(l => l.Exemplares)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(Busca))
            {
                var termo = Busca.Trim().ToLower();
                consulta = consulta.Where(l =>
                    l.Titulo.ToLower().Contains(termo) ||
                    l.Autor.ToLower().Contains(termo) ||
                    l.Categoria!.Nome.ToLower().Contains(termo));
            }

            Livros = await consulta.OrderBy(l => l.Titulo).ToListAsync();
        }
    }
}
