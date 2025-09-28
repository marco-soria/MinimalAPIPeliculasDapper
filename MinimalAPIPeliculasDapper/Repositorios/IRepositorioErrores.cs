using MinimalAPIPeliculasDapper.Entidades;

namespace MinimalAPIPeliculasDapper.Repositorios;

public interface IRepositorioErrores
{
    Task Crear(Error error);
}