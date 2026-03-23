using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CampingLib.Models
{
    public class Component
    {
        public int Id { get; set; }

        public string Naam { get; set; }

        public decimal Prijs { get; set; }

        public int CategorieId { get; set; }
    }
}
