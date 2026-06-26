using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arenio.Domain.Entities
{
    public class CustomerProfile
    {
        public string Id { get; set; }

        public string UserId { get; set; }
        public User User { get; set; }

        

        public DateTime CreatedAt { get; set; }
    }
}
