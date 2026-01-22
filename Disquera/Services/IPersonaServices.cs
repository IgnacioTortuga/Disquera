using Disquera.Dtos;

namespace Disquera.Services
{
    public interface IPersonaServices
    {
        public Task<List<Models.Persona>> ObtenerPersonas();
        public Task<string> AgregarPersona(PersonaDto personaDto);
        public Task<string> ActualizarPersona (int id, PersonaDto personaDto);
        public Task<string> EliminarPersona(int id);
    }
}
