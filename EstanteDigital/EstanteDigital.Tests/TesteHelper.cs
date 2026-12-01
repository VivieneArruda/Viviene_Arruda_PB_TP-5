using EstanteDigital.Data;
using Microsoft.EntityFrameworkCore;

namespace EstanteDigital.Tests
{
    public static class TesteHelper
    {
        public static EstanteDigitalContext CriarContexto()
        {
            var options = new DbContextOptionsBuilder<EstanteDigitalContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var context = new EstanteDigitalContext(options);
            context.Database.EnsureCreated();
            return context;
        }
    }
}
