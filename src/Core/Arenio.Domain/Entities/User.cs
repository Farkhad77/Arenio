using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arenio.Domain.Entities
{
    public class User : IdentityUser
    {
        public ICollection<Booking> Bookings { get; set; }
        public ICollection<Stadium> OwnedStadiums { get; set; }
     
    }
}
