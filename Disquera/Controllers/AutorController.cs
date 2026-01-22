using Disquera.Services;
using Microsoft.AspNetCore.Mvc;
using Disquera.Dtos;
using Disquera.Models;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Disquera.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutorController : ControllerBase
    {
        private readonly IAutorServices _services;
        public AutorController(IAutorServices services)
        {
            _services = services;
        }
        // GET: api/<AutorController>
        [HttpGet]
        public async Task<ActionResult<List<Autor>>> ObtenerAutores()
        {
            var autores = await _services.ObtenerAutores();
            return Ok(autores);
        }


        // POST api/<AutorController>
        [HttpPost]
        public async Task<ActionResult> ActualizarAutor(int id,AutorDto autor)
        {
            var result = await _services.ActualizarAutor(id,autor);
            return Ok(result);
        }

        // PUT api/<AutorController>/5
        [HttpPut]
        public async Task<ActionResult<string>> AgregarDisco( [FromBody] AutorDto autor)
        {
            var result = await _services.AgregarAutor( autor);
            return Ok(result);
        }

        // DELETE api/<AutorController>/5
        [HttpDelete]
        public async Task<ActionResult> Delete(int id) {
            var result = await _services.EliminarAutor(id);
            return Ok(result);
    }
    } 
}
