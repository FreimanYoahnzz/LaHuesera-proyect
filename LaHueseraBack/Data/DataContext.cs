using Microsoft.EntityFrameworkCore;
using LaHueseraControlador.Entidades;

namespace LaHueseraBack.Data;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
    }

    public DbSet<Pelicula> Peliculas { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Prestamo> Prestamos { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<VistaPrestamoDetalle> VistaPrestamos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<VistaPrestamoDetalle>()
            .ToView("VW_PRESTAMOS_DETALLE")
            .HasNoKey();
    }
}
