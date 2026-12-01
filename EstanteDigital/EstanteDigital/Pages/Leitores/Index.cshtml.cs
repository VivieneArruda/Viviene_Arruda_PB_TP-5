using EstanteDigital.Data;
using EstanteDigital.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EstanteDigital.Pages.Leitores
{
    public class IndexModel : PageModel
    {
        private readonly EstanteDigitalContext _context;

        public IndexModel(EstanteDigitalContext context)
        {
            _context = context;
        }

        public List<Leitor> Leitores { get; set; } = new List<Leitor>();

        public async Task OnGetAsync()
        {
            Leitores = await _context.Leitores
                .Include(l => l.Emprestimos)
                .OrderBy(l => l.Nome)
                .ToListAsync();
        }
    }
}
