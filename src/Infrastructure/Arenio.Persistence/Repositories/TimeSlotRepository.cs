using Arenio.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arenio.Persistence.Repositories
{
    public class TimeSlotRepository : Repository<Domain.Entities.TimeSlot>, Application.Abstracts.Repositories.ITimeSlotRepository
    {
        public TimeSlotRepository(ArenioDbContext context) : base(context)
        {
        }
    }
}
