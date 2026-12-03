using Microsoft.EntityFrameworkCore;
using OffFoodApi.Models;
using OffFoodApi.Models.Enuns;

namespace OffFoodApi.Data
{
    public class DataContext : DbContext
    {
        
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        .
        public DbSet<Oferta> TB_OFERTAS { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Oferta>().ToTable("TB_OFERTAS");

           
            modelBuilder.Entity<Oferta>().Property(o => o.PrecoOriginal).HasPrecision(18, 2);
            modelBuilder.Entity<Oferta>().Property(o => o.PrecoPromocional).HasPrecision(18, 2);


            modelBuilder.Entity<Oferta>().Property(o => o.Status).HasDefaultValue(StatusOfertaEnum.Ativa);


            modelBuilder.Entity<Oferta>().Property(o => o.Titulo).HasMaxLength(120).IsRequired();
            modelBuilder.Entity<Oferta>().Property(o => o.Descricao).HasMaxLength(500).IsRequired();
            modelBuilder.Entity<Oferta>().Property(o => o.Categoria).HasMaxLength(80).IsRequired();

         
            modelBuilder.Entity<Oferta>()
                .HasIndex(o => o.Titulo)
                .IsUnique();

           
            modelBuilder.Entity<Oferta>().HasData(
                new Oferta
                {
                    Id = 1,
                    Titulo = "Pizza Margherita em dobro",
                    Descricao = "Duas pizzas margherita pelo preço de uma.",
                    Categoria = "Pizza",
                    PrecoOriginal = 59.90m,
                    PrecoPromocional = 29.95m,
                    Quantidade = 20,
                    JanelaInicio = new DateTime(2026, 12, 1, 18, 0, 0),
                    JanelaFim = new DateTime(2026, 12, 1, 22, 0, 0),
                    Status = StatusOfertaEnum.Ativa
                },
                new Oferta
                {
                    Id = 2,
                    Titulo = "Combo hambúrguer + batata",
                    Descricao = "Hambúrguer artesanal com batata rústica e refrigerante.",
                    Categoria = "Lanche",
                    PrecoOriginal = 42.00m,
                    PrecoPromocional = 32.90m,
                    Quantidade = 15,
                    JanelaInicio = new DateTime(2026, 12, 2, 11, 0, 0),
                    JanelaFim = new DateTime(2026, 12, 2, 15, 0, 0),
                    Status = StatusOfertaEnum.Ativa
                },
                new Oferta
                {
                    Id = 3,
                    Titulo = "Suco natural 500 ml",
                    Descricao = "Sucos de laranja, limão ou maracujá feitos na hora.",
                    Categoria = "Bebida",
                    PrecoOriginal = 12.00m,
                    PrecoPromocional = 7.90m,
                    Quantidade = 30,
                    JanelaInicio = new DateTime(2026, 12, 2, 8, 0, 0),
                    JanelaFim = new DateTime(2026, 12, 2, 20, 0, 0),
                    Status = StatusOfertaEnum.Ativa
                },
                new Oferta
                {
                    Id = 4,
                    Titulo = "Sobremesa do dia",
                    Descricao = "Pudim, mousse ou torta gelada, conforme o estoque do dia.",
                    Categoria = "Sobremesa",
                    PrecoOriginal = 18.00m,
                    PrecoPromocional = 11.90m,
                    Quantidade = 10,
                    JanelaInicio = new DateTime(2026, 12, 3, 12, 0, 0),
                    JanelaFim = new DateTime(2026, 12, 3, 18, 0, 0),
                    Status = StatusOfertaEnum.Pausada
                }
            );
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
           
            configurationBuilder.Properties<string>()
                .HaveColumnType("varchar")
                .HaveMaxLength(200);
        }
    }
}
