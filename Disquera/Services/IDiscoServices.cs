using Disquera.Dtos;
namespace Disquera.Services
{
    public interface IDiscoServices
    {
        public Task<List<Models.Disco>> ObtenerDiscos();
        public Task<string> AgregarDisco(DiscoDto disco);
        public Task<string> ActualizarDisco(int id, ActualizarDiscoDto actualizarDisco);
        public Task<string> EliminarDisco(int id);
    }
}
