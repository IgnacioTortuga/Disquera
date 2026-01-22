using Disquera.Data;
using Disquera.Dtos;
using Disquera.Models;

namespace Disquera.Services
{
    public class DiscoServices : IDiscoServices
    {
        private readonly AppDbContext _context;
        public DiscoServices(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Models.Disco>> ObtenerDiscos()
        {
            return _context.Discos.ToList();
        }
        public async Task<string> AgregarDisco(DiscoDto disco)
        {
            var nuevoDisco = new Models.Disco
            {
                titulo = disco.titulo,
                anyo = disco.anyo,
                discosAutores = new List<DiscoAutor>
                {
                    new DiscoAutor
                    {
                        idAutor = disco.idAutor
                    }
                }
            };
            _context.Discos.Add(nuevoDisco);
            await _context.SaveChangesAsync();
            return "Disco agregado exitosamente";
        }
        public async Task<string> ActualizarDisco(int id, ActualizarDiscoDto actualizarDisco)
        {
            var discoExistente = await _context.Discos.FindAsync(id);
            if (discoExistente != null)
            {
                discoExistente.titulo = actualizarDisco.titulo;
                discoExistente.anyo = actualizarDisco.anyo;
                await _context.SaveChangesAsync();
                return "Disco actualizado exitosamente";
            }
            else
            {
                return "Disco no encontrado";
            }
        }
        public async Task<string> EliminarDisco(int id)
        {
            var disco = await _context.Discos.FindAsync(id);
            if (disco != null)
            {
                _context.Discos.Remove(disco);
                await _context.SaveChangesAsync();
                return "Disco eliminado exitosamente";
            }
            else
            {
                return "Disco no encontrado";
            }
        }
    }
}
