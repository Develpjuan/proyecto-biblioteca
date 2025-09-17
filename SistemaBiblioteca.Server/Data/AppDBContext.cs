using Microsoft.EntityFrameworkCore;
using SistemaBiblioteca.Server.Models;

namespace SistemaBiblioteca.Server.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Rols { get; set; }
        public DbSet<Libro> Libros { get; set; }
        public DbSet<Prestamo> Prestamos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            // Tabla Usuarios
            modelBuilder.Entity<Usuario>(tb =>
            {
                tb.HasKey(col => col.Id);

                tb.Property(col => col.Id)
                .UseIdentityColumn()
                .ValueGeneratedOnAdd();

                tb.Property(col => col.Nombre).HasMaxLength(50);
                tb.Property(col => col.Apellido).HasMaxLength(50);
                tb.Property(col => col.Documento).HasMaxLength(10);
                tb.Property(col => col.Email).HasMaxLength(50);
                tb.Property(col => col.Password).HasMaxLength(250);
                tb.Property(col => col.Estado).IsRequired().HasDefaultValue(true);
                tb.Property(col => col.Rol).IsRequired().HasDefaultValue(2);

                // Declaracion de las FK hacia la tabla Rol
                tb.HasOne<Rol>()
                .WithMany()
                .HasForeignKey("Rol")
                .HasConstraintName("FK_Rol_Usuario")
                .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Usuario>().ToTable("Usuario");

            // Tabla Rol
            modelBuilder.Entity<Rol>(tb =>
            {
                tb.HasKey(col => col.Id);

                tb.Property(col => col.Id)
                .UseIdentityColumn()
                .ValueGeneratedOnAdd();

                tb.Property(col => col.RolNombre).HasMaxLength(15);
            });

            modelBuilder.Entity<Rol>().ToTable("Rol");
            

            // Tabla Libros
            modelBuilder.Entity<Libro>(tb =>
            {
                tb.HasKey(col => col.Id);

                tb.Property(col => col.Id)
                .UseIdentityColumn()
                .ValueGeneratedOnAdd();

                tb.Property(col => col.Titulo).HasMaxLength(200);
                tb.Property(col => col.Autor).HasMaxLength(70);
                tb.Property(col => col.ISBN).HasMaxLength(50);
                tb.Property(col => col.Disponible).IsRequired().HasDefaultValue(true);
            });

            modelBuilder.Entity<Libro>().ToTable("Libro");

            // Tabla Prestamo
            modelBuilder.Entity<Prestamo>(tb =>
            {
                tb.HasKey(col => col.Id);

                tb.Property(col => col.UsuarioId);
                tb.Property(col => col.LibroId);

                tb.Property(col => col.FechaPrestamo);
                tb.Property(col => col.FechaDevolucion);

                // Declaracion de las FK hacia las tablas Usuario y Libro
                tb.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey("UsuarioId")
                .HasConstraintName("FK_Prestamos_Usuario")
                .OnDelete(DeleteBehavior.Restrict);

                tb.HasOne<Libro>()
                .WithMany()
                .HasForeignKey("LibroId")
                .HasConstraintName("FK_Prestamo_Libro")
                .OnDelete(DeleteBehavior.Restrict);

            });
        }
    }
}
