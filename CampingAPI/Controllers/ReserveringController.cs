using Microsoft.AspNetCore.Mvc;
using CampingLib.DAL;
using CampingLib.Models;


namespace CampingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReserveringController : ControllerBase
    {
        private ReserveringDAL dal = new ReserveringDAL();

        [HttpGet]
        public List<Reservering> GetAll()
        {
            return dal.GetAll();
        }

        [HttpGet("{id}")]
        public Reservering GetById(int id)
        {
            return dal.GetById(id);
        }

        [HttpPost]
        public void Add(Reservering r)
        {
            dal.Add(r);
        }

        [HttpPut("{id}")]
        public void Update(int id, Reservering r)
        {
            r.Id = id;
            dal.Update(r);
        }

        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            dal.Delete(id);
        }
    }
}