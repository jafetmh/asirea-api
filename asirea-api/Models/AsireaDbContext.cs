using Microsoft.EntityFrameworkCore;

namespace asirea_api.Models
{
    public class AsireaDbContext : DbContext
    {
        public AsireaDbContext(DbContextOptions<AsireaDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Publicacion> Publicaciones { get; set; }
        public DbSet<Documento> Documentos { get; set; }
        public DbSet<CategoriaPublicacion> CategoriasPublicacion { get; set; }
        public DbSet<MiembroBase> Miembros { get; set; }
        public DbSet<MiembroDeJunta> MiembrosDeJunta { get; set; }
        public DbSet<Administrativo> Administrativos { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Publicacion>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Titulo)
                .IsRequired()
                .HasMaxLength(200);

                entity.Property(e => e.Descripcion)
                    .IsRequired()
                    .HasMaxLength(2000);

                entity.Property(e => e.ImagenUrl)
                    .HasMaxLength(500);

                entity.Property(e => e.FechaCreacion)
                   .HasDefaultValueSql("NOW()");

                //relacion con categoria
                entity.HasOne(e => e.Categoria)
                .WithMany(c => c.Publicaciones)
                .HasForeignKey(e => e.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

                //Indices para rendimiento
                entity.HasIndex(e => e.CategoriaId);
                entity.HasIndex(e => e.FechaCreacion);
                entity.HasIndex(e => new { e.CategoriaId, e.FechaCreacion });
            });

            modelBuilder.Entity<Documento>()
                .HasOne(d => d.Publicacion)
                .WithMany(p => p.Documentos)
                .HasForeignKey(d => d.PublicacionId)
                .OnDelete(DeleteBehavior.Cascade);

            //Configuracion del modelo de Categoria publicacion
            modelBuilder.Entity<CategoriaPublicacion>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(100);

                entity.Property(e => e.Slug)
                .IsRequired()
                .HasMaxLength(100);

                entity.HasIndex(e => e.Slug).IsUnique();

                //datos iniciales
                entity.HasData(
                    new CategoriaPublicacion { Id = 1, Nombre = "Noticia", Slug = "noticias", Activa = true, Orden = 1 },
                    new CategoriaPublicacion { Id = 2, Nombre = "Proyecto", Slug = "proyectos", Activa = true, Orden = 2 },
                    new CategoriaPublicacion { Id = 3, Nombre = "Ficha Técnica", Slug = "fichas-tecnicas", Activa = true, Orden = 3 }
                );

            });

            // Configuración TPH para MiembroBase
            modelBuilder.Entity<MiembroBase>()
                .ToTable("Miembros")
                .HasDiscriminator<string>("TipoMiembro")
                .HasValue<MiembroDeJunta>("Junta")
                .HasValue<Administrativo>("Administrativo");


        }
    }
}
