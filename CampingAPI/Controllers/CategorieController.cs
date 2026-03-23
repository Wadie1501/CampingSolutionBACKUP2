using Microsoft.AspNetCore.Mvc;
using CampingLib.DAL;
using CampingLib.Models;

namespace CampingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategorieController : ControllerBase
    {
        private CategorieDAL dal = new CategorieDAL();

        [HttpGet]
        public List<Categorie> GetAll()
        {
            return dal.GetAll();
        }

        [HttpGet("{id}")]
        public Categorie GetById(int id)
        {
            return dal.GetById(id);
        }

        [HttpPost]
        public void Add(Categorie c)
        {
            dal.Add(c);
        }

        [HttpPut("{id}")]
        public void Update(int id, Categorie c)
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
