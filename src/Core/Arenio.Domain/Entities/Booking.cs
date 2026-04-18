using Arenio.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arenio.Domain.Entities
{
    public class Booking : BaseEntity
    {

        public string UserId { get; set; }
        public User User { get; set; }

        public Guid StadiumId { get; set; }
        public Stadium Stadium { get; set; }

        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public decimal TotalPrice { get; set; }

        public BookingStatus Status { get; set; } // Pending, Confirmed, Cancelled

        // Navigation
        public Payment Payment { get; set; }
    }
}
