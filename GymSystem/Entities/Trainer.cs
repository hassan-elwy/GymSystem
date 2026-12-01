using GymSystem.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.Entities
{
    public class Trainer:GymUser
    {
        public speciality Specialty { get; set; }

        public DateTime HiredAt { get; set; }

        public ICollection<Session> sessions { get; set; } = new List<Session>();

    }
}
