using Arenio.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arenio.Application.DTOs.StadiumDtos
{
    public class StadionPendingDto
    {
        public class PendingStadiumDto
        {
            public Guid Id { get; set; }

            public string Name { get; set; }

            public string City { get; set; }

            public string OwnerName { get; set; }

            public DateTime CreatedAt { get; set; }

            public StadiumVerificationStatus VerifyStatus { get; set; }
        }
    }
}
