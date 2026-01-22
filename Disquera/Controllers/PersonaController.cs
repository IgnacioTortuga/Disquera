using Disquera.Dtos;
using Disquera.Models;
using Disquera.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Disquera.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonasController : ControllerBase
    {
        private readonly IPersonaServices _personaServices;
        public PersonasController(IPersonaServices personaServices)
        {
            _personaServices = personaServices;
        }
        // GET: api/<CancionesController>
        [HttpGet]
        public async Task<ActionResult<List<Cancion>>> ObtenerCanciones()
        {
            var persona = await _personaServices.ObtenerPersonas();
            return Ok(persona);
        }

        // POST api/<CancionesController>
        [HttpPost]
        public async Task<ActionResult> ActualizarPersona(int id, PersonaDto personaDto)
        {
            var persona = await _personaServices.ActualizarPersona(id, personaDto);
            return Ok(persona);
        }

        // PUT api/<CancionesController>/5
        [HttpPut]
        public async Task<ActionResult<string>> AgregarPersona([FromBody] PersonaDto personaDto)
        {
            var persona = await _personaServices.AgregarPersona(personaDto);
            return Ok(persona);
        }

        // DELETE api/<CancionesController>/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<string>> EliminarPersona(int id)
        {
            var persona = await _personaServices.EliminarPersona(id);
            return Ok(persona);
        }
    }
}
