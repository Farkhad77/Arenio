using Arenio.Application.DTOs.StadiumDtos;
using Arenio.Application.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arenio.Application.Abstracts.Services
{
    public interface IStadiumService
    {
        Task<BaseResponse<string?>> CreateStadium(StadiumCreateDto dto);
        Task<BaseResponse<string?>> UpdateStadiumAsync(StadiumUpdateDto dto);
        Task<BaseResponse<string?>> DeleteStadium(StadiumDeleteDto dto);
    }
}
