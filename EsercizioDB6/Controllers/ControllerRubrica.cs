using EsercizioDB6.Model;
using EsercizioDB6.Service;
using Microsoft.AspNetCore.Mvc;

namespace EsercizioDB6.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RubricaController : ControllerBase
    {
        private readonly IServiceRubrica _Service;
        public RubricaController(IServiceRubrica service)
        {
            _Service = service;
        }
        [HttpGet("Contatti")]
        public ActionResult<IEnumerable<Contatto>> GetAll() => Ok(_Service.GetAll());

        [HttpGet("Contatto/{Id}")]
        public ActionResult<Contatto?> GetById(int Id)
        {
            var contatto = _Service.GetById(Id);
            if (contatto is null) return NotFound();
            return Ok(contatto);

        }
        [HttpPost("Contatto")]
        public ActionResult<Contatto> Add(Contatto contatto)
        {
            var nuovo = _Service.Add(contatto);
            return CreatedAtAction(nameof(GetById), new { Id = nuovo.Id }, nuovo);
        }
        [HttpPut("Contatto/{Id}")]
        public ActionResult Update(int Id, Contatto contatto) 
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var aggiorna = _Service.Update(Id,contatto);
            if (!aggiorna) return NotFound();
            return NoContent();
        }
        [HttpDelete("Contatto/{Id}")]
        public ActionResult Delete(int Id) 
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var cancella = _Service.Delete(Id);
            if (!cancella) return NotFound();
            return NoContent();

        }
    }
        
}
