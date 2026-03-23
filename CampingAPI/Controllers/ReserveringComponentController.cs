using Microsoft.AspNetCore.Mvc;
using CampingLib.DAL;
using CampingLib.Models;


namespace CampingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReserveringComponentController : ControllerBase
    {
        private ReserveringComponentDAL dal = new ReserveringComponentDAL();

        [HttpGet]
        public List<ReserveringComponent> GetAll()
        {
            return dal.GetAll();
        }

        [HttpGet("{id}")]
        public ReserveringComponent GetById(int id)
        {
            return dal.GetById(id);
        }

        [HttpPost]
        public void Add(ReserveringComponent rc)
        {
            dal.Add(rc);
        }

        [HttpPut("{id}")]
        public void Update(int id, ReserveringComponent rc)
        {
            rc.Id = id;
            dal.Update(rc);
        }

        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            dal.Delete(id);
        }
    }
}
