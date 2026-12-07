using Microsoft.EntityFrameworkCore;
using Productos.Dominio.Entidades;

namespace Productos.Infraestructura.Persistencia;

public class ContextoProductos : DbContext
{
    public ContextoProductos(DbContextOptions<ContextoProductos> opciones)
        : base(opciones)
    {
    }

    public DbSet<Producto> Productos => Set<Producto>();

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        modelo.ApplyConfigurationsFromAssembly(typeof(ContextoProductos).Assembly);
    }
}
