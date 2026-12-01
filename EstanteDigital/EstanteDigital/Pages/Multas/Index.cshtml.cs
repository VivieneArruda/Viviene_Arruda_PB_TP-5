using EstanteDigital.Models;
using EstanteDigital.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EstanteDigital.Pages.Multas
{
    public class IndexModel : PageModel
    {
        private readonly BibliotecaService _service;

        public IndexModel(BibliotecaService service)
        {
            _service = service;
        }

        public List<Multa> Multas { get; set; } = new List<Multa>();

        public double TotalPendente { get; set; }

        public async Task OnGetAsync()
        {
            Multas = await _service.ListarMultasAsync();
            TotalPendente = Multas.Where(m => !m.Paga).Sum(m => m.Valor);
        }

        public async Task<IActionResult> OnPostPagarAsync(int id)
        {
            var resultado = await _service.PagarMultaAsync(id);
            if (resultado.Sucesso)
            {
                TempData["Mensagem"] = resultado.Mensagem;
            }
            else
            {
                TempData["Erro"] = resultado.Mensagem;
            }
            return RedirectToPage();
        }
    }
}
