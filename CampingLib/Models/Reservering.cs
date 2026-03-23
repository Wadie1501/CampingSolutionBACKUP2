using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CampingLib.Models
{
    public class Reservering
    {
        public int Id { get; set; }

        public int CampingPlaatsId { get; set; }

        public string Naam { get; set; }

        public string Email { get; set; }

        public DateTime AankomstDatum { get; set; }

        public DateTime VertrekDatum { get; set; }
    }
}
