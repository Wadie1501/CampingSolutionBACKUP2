using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CampingLib.Models
{
    public class ReserveringComponent
    {
        public int Id { get; set; }

        public int ReserveringId { get; set; }

        public int ComponentId { get; set; }

        public int Aantal { get; set; }
    }
}