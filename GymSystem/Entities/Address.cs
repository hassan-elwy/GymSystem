using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.Entities
{
    public class Address
    {

        public int BuildingNumber { get; set; }= default!;

        public string City { get; set; } = default!;

        public string Country { get; set; }= default!;

    }
}
