using Microsoft.EntityFrameworkCore;

namespace Productos.Infraestructura.Persistencia;

public class ContextoProductos : DbContext
{
    public ContextoProductos(DbContextOptions<ContextoProductos> opciones)
        : base(opciones)
    {
    }
}
