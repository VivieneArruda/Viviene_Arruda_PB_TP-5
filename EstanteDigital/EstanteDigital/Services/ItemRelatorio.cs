namespace EstanteDigital.Services
{
    public class ItemRelatorio
    {
        public string Categoria { get; set; } = string.Empty;

        public int Disponiveis { get; set; }

        public int Emprestados { get; set; }

        public int EmAtraso { get; set; }

        public int ReservasAtivas { get; set; }

        public double MultasPendentes { get; set; }
    }
}
