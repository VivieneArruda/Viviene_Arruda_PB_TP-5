using EstanteDigital.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EstanteDigital.Pages.Relatorio
{
    public class IndexModel : PageModel
    {
        private readonly BibliotecaService _service;

        public IndexModel(BibliotecaService service)
        {
            _service = service;
        }

        public List<ItemRelatorio> Itens { get; set; } = new List<ItemRelatorio>();

        public List<(string Titulo, int Quantidade)> MaisEmprestados { get; set; } = new List<(string Titulo, int Quantidade)>();

        public async Task OnGetAsync()
        {
            Itens = await _service.GerarRelatorioAsync(DateTime.Today);
            MaisEmprestados = await _service.MaisEmprestadosAsync();
        }
    }
}
