using AutoMapper;
using MinimalAPIPeliculasDapper.Repositorios;

namespace MinimalAPIPeliculasDapper.DTOs;

public struct ObtenerGeneroPorIdPeticionDTO
{
    public int Id { get; set; }
    public IRepositorioGeneros Repositorio { get; set; }
    public IMapper Mapper { get; set; }
}
