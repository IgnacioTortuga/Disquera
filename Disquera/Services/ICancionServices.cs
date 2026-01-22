using Disquera.Dtos;
using Disquera.Models;

namespace Disquera.Services
{
    public interface ICancionServices
    {
        public Task<List<Cancion>> ObtenerCanciones();
        public Task<string> AgregarCancion(CancionDto cancionDto);
        public Task<string> ActualizarCancion(int id, CancionDto cancionDto);
        public Task<string> EliminarCanciones(int id);
    }
}
