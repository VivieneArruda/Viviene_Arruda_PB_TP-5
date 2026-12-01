using EstanteDigital.Data;
using EstanteDigital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EstanteDigital.Pages.Leitores
{
    public class AvisosModel : PageModel
    {
        private readonly EstanteDigitalContext _context;

        public AvisosModel(EstanteDigitalContext context)
        {
            _context = context;
        }

        public Leitor Leitor { get; set; } = default!;

        public List<Aviso> Avisos { get; set; } = new List<Aviso>();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var leitor = await _context.Leitores.FindAsync(id);
            if (leitor == null)
            {
                return NotFound();
            }

            Leitor = leitor;
            Avisos = await _context.Avisos
                .Where(a => a.LeitorId == id)
                .OrderByDescending(a => a.DataEnvio)
                .ThenByDescending(a => a.Id)
                .ToListAsync();
            return Page();
        }
    }
}
