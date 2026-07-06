using Arenio.Application.DTOs.BookingDtos;
using Arenio.Application.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arenio.Application.Abstracts.Services
{
    public interface IBookingService
    {
        Task<BaseResponse<string?>> CreateBookingAsync(BookingCreateDto dto);

        Task<BaseResponse<bool>> CancelBookingAsync(Guid id);

        Task<BaseResponse<bool>> ConfirmBookingAsync(Guid id);
        Task<BaseResponse<List<BookingDto>>> GetUserBookingsAsync(string userId);

        Task<BaseResponse<BookingDto?>> GetByIdAsync(Guid id);
        Task<BaseResponse<List<BookingGetMyDto>>> GetMyBookingsAsync();
    }
}
