using Arenio.Domain.Entities;
using Arenio.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arenio.Application.Abstracts.Services
{
    public interface IElasticSearchService
    {
        Task IndexStadiumAsync(Stadium stadium);
        Task DeleteStadiumAsync(Guid id);
        Task UpdateStadiumAsync(Stadium stadium);
        Task<List<StadiumDocument>> SearchAsync(string text);
    }
}
