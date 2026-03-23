using Microsoft.AspNetCore.Mvc;
using CampingLib.DAL;
using CampingLib.Models;


namespace CampingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComponentController : ControllerBase
    {
        private ComponentDAL dal = new ComponentDAL();

        [HttpGet]
        public List<Component> GetAll()
        {
            return dal.GetAll();
        }

        [HttpGet("{id}")]
        public Component GetById(int id)
        {
            return dal.GetById(id);
        }

        [HttpPost]
        public void Add(Component c)
        {
            dal.Add(c);
        }

        [HttpPut("{id}")]
        public void Update(int id, Component c)
        {
            c.Id = id;
            dal.Update(c);
        }

        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            dal.Delete(id);
        }
    }
}