using EstanteDigital.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EstanteDigital.Pages
{
    public class IndexModel : PageModel
    {
        private readonly BibliotecaService _service;

        public IndexModel(BibliotecaService service)
        {
            _service = service;
        }

        public ResumoBalcao Resumo { get; set; } = new ResumoBalcao();

        public async Task OnGetAsync()
        {
            Resumo = await _service.GerarResumoAsync(DateTime.Today);
        }
    }
}
