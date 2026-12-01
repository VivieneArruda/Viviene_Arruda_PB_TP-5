using EstanteDigital.Models;
using EstanteDigital.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EstanteDigital.Pages.Emprestimos
{
    public class IndexModel : PageModel
    {
        private readonly BibliotecaService _service;

        public IndexModel(BibliotecaService service)
        {
            _service = service;
        }

        [BindProperty(SupportsGet = true)]
        public string? Filtro { get; set; }

        public List<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();

        public DateTime Hoje { get; set; } = DateTime.Today;

        public async Task OnGetAsync()
        {
            Emprestimos = await _service.ListarEmprestimosAsync(Filtro, Hoje);
        }

        public async Task<IActionResult> OnPostRenovarAsync(int id)
        {
            var resultado = await _service.RenovarEmprestimoAsync(id, DateTime.Today);
            if (resultado.Sucesso)
            {
                TempData["Mensagem"] = resultado.Mensagem;
            }
            else
            {
                TempData["Erro"] = resultado.Mensagem;
            }
            return RedirectToPage(new { Filtro });
        }
    }
}
