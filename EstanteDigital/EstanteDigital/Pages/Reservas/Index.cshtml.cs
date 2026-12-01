using EstanteDigital.Models;
using EstanteDigital.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EstanteDigital.Pages.Reservas
{
    public class IndexModel : PageModel
    {
        private readonly BibliotecaService _service;

        public IndexModel(BibliotecaService service)
        {
            _service = service;
        }

        public List<Reserva> Reservas { get; set; } = new List<Reserva>();

        public async Task OnGetAsync()
        {
            Reservas = await _service.ListarReservasAtivasAsync();
        }

        public async Task<IActionResult> OnPostCancelarAsync(int id)
        {
            var resultado = await _service.CancelarReservaAsync(id);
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
