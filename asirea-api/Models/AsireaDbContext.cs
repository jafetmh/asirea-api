using Microsoft.EntityFrameworkCore;

namespace asirea_api.Models
{
    public class AsireaDbContext: DbContext
    {
        public AsireaDbContext(DbContextOptions<AsireaDbContext> options):base(options) {}

        public DbSet<User> Users { get; set; }
        public DbSet<Noticia> Noticias { get; set; }
        public DbSet<Informe> Informes { get; set; }
        public DbSet<Colaborador> Colaboradores { get; set; }

        public DbSet<Fichatecnica> Fichastecnicas { get; set; }
        public DbSet<Proyecto> Proyectos { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ClaseBase>().ToTable("ContenidoBase").UseTptMappingStrategy();
            modelBuilder.Entity<Noticia>().ToTable("Noticias");
            modelBuilder.Entity<Informe>().ToTable("Informes");
            modelBuilder.Entity<Colaborador>().ToTable("Colaboradores");
            modelBuilder.Entity<Fichatecnica>().ToTable("Fichastecnicas");
            modelBuilder.Entity<Proyecto>().ToTable("Proyectos");
            

            modelBuilder.Entity<ClaseBase>(entity =>
            {
                entity.Property(e => e.FechaCreacion)
                   .HasDefaultValueSql("NOW()");
            });


        }
    }
}
