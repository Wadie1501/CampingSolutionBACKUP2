using Microsoft.AspNetCore.Mvc;
using CampingLib.DAL;
using CampingLib.Models;

namespace CampingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CampingPlaatsController : ControllerBase
    {
        private CampingPlaatsDAL dal = new CampingPlaatsDAL();

        // GET: api/CampingPlaats
        [HttpGet]
        public IActionResult GetAll()
        {
            var lijst = dal.GetAll();
            return Ok(lijst);
        }

        // GET: api/CampingPlaats/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var cp = dal.GetById(id);
            if (cp == null) return NotFound();
            return Ok(cp);
        }

        // POST: api/CampingPlaats
        [HttpPost]
        public IActionResult Add([FromBody] CampingPlaats cp)
        {
            dal.Add(cp);
            return Ok();
        }

        // PUT: api/CampingPlaats/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] CampingPlaats cp)
        {
            cp.Id = id;
            dal.Update(cp);
            return Ok();
        }

        // DELETE: api/CampingPlaats/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            dal.Delete(id);
            return Ok();
        }
    }
}