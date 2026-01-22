using Disquera.Dtos;
using Disquera.Models;
using Disquera.Services;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Disquera.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CancionesController : ControllerBase
    {
        private readonly  ICancionServices _cancionServices;
        public CancionesController(ICancionServices cancionServices)
        {
            _cancionServices = cancionServices;
        }
        // GET: api/<CancionesController>
        [HttpGet]
       public async Task<ActionResult<List<Cancion>>> ObtenerCanciones()
        {
            var canciones = await _cancionServices.ObtenerCanciones();
            return Ok(canciones);
        }
       

        // POST api/<CancionesController>
        [HttpPost]
        public async Task<ActionResult<string>> ActualizarCanciones(int id, CancionDto cancionDto)
        {
            var cancion = await _cancionServices.ActualizarCancion(id, cancionDto);
            return Ok(cancion);
        }

        // PUT api/<CancionesController>/5
        [HttpPut]
        public async Task<ActionResult<string>> AgregarCancion(CancionDto cancion)
        {
            var canciones = await _cancionServices.AgregarCancion(cancion);
                return Ok(cancion);
        }

        // DELETE api/<CancionesController>/5
        [HttpDelete]
        public async Task<ActionResult<string>> EliminarCancion (int id)
        {
            var canciones = await _cancionServices.EliminarCanciones (id);
            return Ok(canciones);
        }
    }
}
