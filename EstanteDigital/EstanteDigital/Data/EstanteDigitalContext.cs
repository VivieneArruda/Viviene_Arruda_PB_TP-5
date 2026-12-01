using EstanteDigital.Models;
using Microsoft.EntityFrameworkCore;

namespace EstanteDigital.Data
{
    public class EstanteDigitalContext : DbContext
    {
        public EstanteDigitalContext(DbContextOptions<EstanteDigitalContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Leitor> Leitores { get; set; }
        public DbSet<Bibliotecario> Bibliotecarios { get; set; }
        public DbSet<Gestor> Gestores { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Livro> Livros { get; set; }
        public DbSet<Exemplar> Exemplares { get; set; }
        public DbSet<Emprestimo> Emprestimos { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Multa> Multas { get; set; }
        public DbSet<Aviso> Avisos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>()
                .HasDiscriminator<string>("Perfil")
                .HasValue<Leitor>("Leitor")
                .HasValue<Bibliotecario>("Bibliotecario")
                .HasValue<Gestor>("Gestor");

            modelBuilder.Entity<Exemplar>()
                .HasIndex(e => e.CodigoBarras)
                .IsUnique();

            modelBuilder.Entity<Emprestimo>()
                .HasOne(e => e.Multa)
                .WithOne(m => m.Emprestimo)
                .HasForeignKey<Multa>(m => m.EmprestimoId);

            modelBuilder.Entity<Emprestimo>()
                .HasOne(e => e.Leitor)
                .WithMany(l => l.Emprestimos)
                .HasForeignKey(e => e.LeitorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Emprestimo>()
                .HasOne(e => e.Exemplar)
                .WithMany(x => x.Emprestimos)
                .HasForeignKey(e => e.ExemplarId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Exemplar>()
                .HasOne(e => e.Livro)
                .WithMany(l => l.Exemplares)
                .HasForeignKey(e => e.LivroId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Livro>()
                .HasOne(l => l.Categoria)
                .WithMany(c => c.Livros)
                .HasForeignKey(l => l.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Multa>()
                .HasOne(m => m.Leitor)
                .WithMany()
                .HasForeignKey(m => m.LeitorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { Id = 1, Nome = "Tecnologia" },
                new Categoria { Id = 2, Nome = "Gestão" },
                new Categoria { Id = 3, Nome = "Literatura" });

            modelBuilder.Entity<Livro>().HasData(
                new Livro { Id = 1, Titulo = "Código Limpo", Autor = "Robert C. Martin", CategoriaId = 1 },
                new Livro { Id = 2, Titulo = "Java Efetivo", Autor = "Joshua Bloch", CategoriaId = 1 },
                new Livro { Id = 3, Titulo = "Padrões de Projeto", Autor = "Gamma e outros", CategoriaId = 1 },
                new Livro { Id = 4, Titulo = "Scrum", Autor = "Jeff Sutherland", CategoriaId = 2 },
                new Livro { Id = 5, Titulo = "O Pequeno Príncipe", Autor = "Antoine de Saint-Exupéry", CategoriaId = 3 });

            modelBuilder.Entity<Exemplar>().HasData(
                new Exemplar { Id = 1, CodigoBarras = "EX-TEC-001", LivroId = 1, Situacao = "DISPONIVEL" },
                new Exemplar { Id = 2, CodigoBarras = "EX-TEC-002", LivroId = 1, Situacao = "DISPONIVEL" },
                new Exemplar { Id = 3, CodigoBarras = "EX-TEC-003", LivroId = 2, Situacao = "EMPRESTADO" },
                new Exemplar { Id = 4, CodigoBarras = "EX-TEC-004", LivroId = 3, Situacao = "DISPONIVEL" },
                new Exemplar { Id = 5, CodigoBarras = "EX-GES-001", LivroId = 4, Situacao = "DISPONIVEL" },
                new Exemplar { Id = 6, CodigoBarras = "EX-LIT-001", LivroId = 5, Situacao = "DISPONIVEL" },
                new Exemplar { Id = 7, CodigoBarras = "EX-LIT-002", LivroId = 5, Situacao = "DISPONIVEL" });

            modelBuilder.Entity<Leitor>().HasData(
                new Leitor { Id = 1, Nome = "Ana Souza", Email = "ana.souza@empresa.com", Matricula = "MAT-001", SaldoMultas = 0 },
                new Leitor { Id = 2, Nome = "Bruno Lima", Email = "bruno.lima@empresa.com", Matricula = "MAT-002", SaldoMultas = 0 },
                new Leitor { Id = 3, Nome = "Carla Mendes", Email = "carla.mendes@empresa.com", Matricula = "MAT-003", SaldoMultas = 0 },
                new Leitor { Id = 4, Nome = "Diego Rocha", Email = "diego.rocha@empresa.com", Matricula = "MAT-004", SaldoMultas = 0 });

            modelBuilder.Entity<Bibliotecario>().HasData(
                new Bibliotecario { Id = 5, Nome = "Marta Alves", Email = "marta.alves@empresa.com", RegistroFuncional = "RF-100" });

            modelBuilder.Entity<Gestor>().HasData(
                new Gestor { Id = 6, Nome = "Paulo Nunes", Email = "paulo.nunes@empresa.com", Area = "Biblioteca Corporativa" });

            modelBuilder.Entity<Emprestimo>().HasData(
                new Emprestimo
                {
                    Id = 1,
                    LeitorId = 2,
                    ExemplarId = 3,
                    DataRetirada = new DateTime(2026, 11, 1),
                    DataPrevistaDevolucao = new DateTime(2026, 11, 16),
                    Situacao = "EM_ANDAMENTO",
                    Renovado = false
                });
        }
    }
}
