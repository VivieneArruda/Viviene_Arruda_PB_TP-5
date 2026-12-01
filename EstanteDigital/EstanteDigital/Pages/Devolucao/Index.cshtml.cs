using EstanteDigital.Models;
using EstanteDigital.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EstanteDigital.Pages.Devolucao
{
    public class IndexModel : PageModel
    {
        private readonly BibliotecaService _service;

        public IndexModel(BibliotecaService service)
        {
            _service = service;
        }

        [BindProperty]
        public string? CodigoBarras { get; set; }

        [BindProperty]
        public DateTime DataDevolucao { get; set; } = DateTime.Today;

        public List<Emprestimo> Emprestados { get; set; } = new List<Emprestimo>();

        public async Task OnGetAsync()
        {
            Emprestados = await _service.ListarEmprestadosAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var resultado = await _service.RegistrarDevolucaoAsync(CodigoBarras ?? string.Empty, DataDevolucao);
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
