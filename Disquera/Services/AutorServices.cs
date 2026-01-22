using Disquera.Data;
using Disquera.Dtos;
using Disquera.Models;
using Microsoft.EntityFrameworkCore;

namespace Disquera.Services
{
    public class AutorServices : IAutorServices
    {
        private readonly AppDbContext _context;
        public AutorServices(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Autor>> ObtenerAutores()
        {
            return await _context.Autores.ToListAsync();
        }
        public async Task<string> AgregarAutor(AutorDto autorDto)
        {
            var autor = new Autor
            {
                nombre = autorDto.nombre
            };
            _context.Autores.Add(autor);
            await _context.SaveChangesAsync();
            return "Autor agregado exitosamente";
        }
        public async Task<string> ActualizarAutor(int id, AutorDto autorDto)
        {
            var autor = await _context.Autores.FirstOrDefaultAsync(a => a.idAutor == id);
            if (autor != null)
            {
                autor.nombre = autorDto.nombre;
                await _context.SaveChangesAsync();
                return "Autor actualizado exitosamente";
            }
            else
            {
                return "Autor no encontrado";
            }

        }
        public async Task<string> EliminarAutor(int id)
        {
            var autor = await _context.Autores.FirstOrDefaultAsync(a => a.idAutor == id);
            if (autor != null)
            {
                _context.Autores.Remove(autor);
                await _context.SaveChangesAsync();
                return "Autor eliminado exitosamente";
            }
            else
            {
                return "Autor no encontrado";
            }
        }
    }
}
