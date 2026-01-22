using Disquera.Models;
using Disquera.Dtos;

namespace Disquera.Services
{
    public interface IAutorServices
    {
        public Task<List<Autor>> ObtenerAutores();
        public Task<string> AgregarAutor(AutorDto autor);
        public Task<string> ActualizarAutor(int id, AutorDto autor);
        public Task<string> EliminarAutor(int id);
    }
}
