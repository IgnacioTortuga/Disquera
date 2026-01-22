using Disquera.Dtos;
using Disquera.Models;
using Disquera.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Disquera.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiscoController : ControllerBase
    {
        private readonly IDiscoServices _services;
        public DiscoController(IDiscoServices services) {
            _services = services;
        }
        // GET: api/<DiscoController>
        [HttpGet]
        public async Task<ActionResult<List<Disco>>> ObtenerCaciones()
        {
            var disco = await _services.ObtenerDiscos();
            return Ok(disco);
        }
      

        // POST api/<DiscoController>
        [HttpPost]
       public async Task<ActionResult> ActualizarDiscos(int id, ActualizarDiscoDto actualizarDisco)
        {
            var disco = await _services.ActualizarDisco(id, actualizarDisco);
            return Ok(disco);
        }

        // PUT api/<DiscoController>/5
        [HttpPut]
        public async Task<ActionResult> AgregarDiscos([FromBody] DiscoDto discoDto)
        {
            var disco = await _services.AgregarDisco(discoDto);
            return Ok(disco);
        }

        // DELETE api/<DiscoController>/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarDisco(int id)
        {
            var disco = await _services.EliminarDisco(id);
            return Ok(disco);
        }
    }
}
