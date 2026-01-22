using Disquera.Data;
using Disquera.Dtos;
using Disquera.Models;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

namespace Disquera.Services
{
    public class PersonaServices : IPersonaServices
    {
        private readonly AppDbContext _context;
        public PersonaServices(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Persona>> ObtenerPersonas()
        {
            return _context.Personas.ToList();
        }
        public async Task<string> AgregarPersona(PersonaDto persona)
        {
            var nuevaPersona = await _context.Personas.FirstOrDefaultAsync(p => p.Nombre == persona.nombre && p.ap1 == persona.ap1 && p.ap2 == persona.ap2);
            if (nuevaPersona == null)
            {
                nuevaPersona = new Models.Persona
                {
                    Nombre = persona.nombre,
                    ap1 = persona.ap1,
                    ap2 = persona.ap2,
                    telefono = persona.telefono

                };
                _context.Personas.Add(nuevaPersona);
                await _context.SaveChangesAsync();
                return "Persona agregada exitosamente";
            }
            else
            {
                return "La persona ya existe en la base de datos";
            }
        }
        public async Task<string> ActualizarPersona(int id, PersonaDto personaDto)
        {
            var Persona = await _context.Personas.FirstOrDefaultAsync(p => p.Id == id);
            if (Persona != null)
            {
                Persona.Nombre = personaDto.nombre;
                Persona.ap1 = personaDto.ap1;
                Persona.ap2 = personaDto.ap2;
                Persona.telefono = personaDto.telefono;
                await _context.SaveChangesAsync();
                return "Actualizado Correctamente";

            }
            else { return "Cliente no encontrado"; }
        }
        public async Task<string> EliminarPersona(int id)
        {
            var persona = await _context.Personas.FirstOrDefaultAsync(p => p.Id == id);
            if (persona != null)
            {
                _context.Personas.Remove(persona);
                await _context.SaveChangesAsync();
                return "Eliminada con exito";
            }
            else
            {
                return "No se encontro";
            }
        }
    }
}
