using Microsoft.AspNetCore.Identity;

namespace MinimalAPIPeliculasDapper.Servicios;

public interface IServicioUsuarios
{
    Task<IdentityUser?> ObtenerUsuario();
}
