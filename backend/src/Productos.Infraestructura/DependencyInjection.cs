using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Productos.Infraestructura.Persistencia;

namespace Productos.Infraestructura;

public static class DependencyInjection
{
    public static IServiceCollection AgregarInfraestructura(
        this IServiceCollection servicios,
        IConfiguration configuracion)
    {
        var cadenaConexion = configuracion["CadenasConexion:Productos"];

        if (string.IsNullOrWhiteSpace(cadenaConexion))
        {
            throw new InvalidOperationException(
                "Falta configurar la cadena de conexión CadenasConexion:Productos.");
        }

        servicios.AddDbContext<ContextoProductos>(opciones => opciones.UseNpgsql(cadenaConexion));

        return servicios;
    }
}
