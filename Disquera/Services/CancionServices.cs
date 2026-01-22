using Disquera.Data;
using Disquera.Dtos;
using Disquera.Models;
using Microsoft.EntityFrameworkCore;

namespace Disquera.Services
{
    public class CancionServices : ICancionServices
    {
        private readonly AppDbContext _context;
        public CancionServices(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Cancion>> ObtenerCanciones()
        {
            return await _context.Canciones.ToListAsync();
        }
        public async Task<string> AgregarCancion(CancionDto cancionDto)
        {
            var cancion = new Cancion
            {
                titulo = cancionDto.titulo,
                duracion = cancionDto.duracion,
                discosCanciones = new List<DiscoCancion>
                {
                    new DiscoCancion
                    {
                        idDisco = cancionDto.idDisco
                    }
                }
            };
            _context.Canciones.Add(cancion);
            await _context.SaveChangesAsync();
            return "Cancion agregada exitosamente";
        }
        public async Task<string> ActualizarCancion(int id, CancionDto cancionDto)
        {
            var cancion = await _context.Canciones.FirstOrDefaultAsync(c => c.idCancion == id);
            if (cancion != null)
            {
                cancion.titulo = cancionDto.titulo;
                cancion.duracion = cancionDto.duracion;
                await _context.SaveChangesAsync();
                return "Cancion actualizada exitosamente";
            }
            else
            {
                return "Cancion no encontrada";
            }

        }
        public async Task<string> EliminarCanciones(int id)
        {
            var cancion = await _context.Canciones.FirstOrDefaultAsync(c => c.idCancion == id);
            if (cancion != null)
            {
                _context.Canciones.Remove(cancion);
                await _context.SaveChangesAsync();
                return "Cancion Eliminada con exito";
            }
            else
            {
                return "Cancion no encontrado";
            }
        }
    }
}
