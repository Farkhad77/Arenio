using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Arenio.Domain.Entities
{
    public class Stadium : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public string City { get; set; }
        public string Address { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public decimal PricePerHour { get; set; }

        public string Size { get; set; } // 5x5, 7x7, 11x11
        public string SurfaceType { get; set; }

        // FK → OWNER PROFILE
        public string StadiumOwnerProfileId { get; set; }
        public StadiumOwnerProfile StadiumOwnerProfile { get; set; }

        // Navigation
        public ICollection<Booking> Bookings { get; set; }
        public ICollection<TimeSlot> TimeSlots { get; set; }
    }
}

