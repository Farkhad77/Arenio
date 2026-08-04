using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arenio.Application.DTOs.BookingDtos
{
    public record class BookingPreviewDto
    {
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }

        public bool IsAvailable { get; set; }
        public decimal EstimatedPrice { get; set; }
    }
}

