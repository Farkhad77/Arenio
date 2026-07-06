using Arenio.Application.Abstracts.Services;
using Arenio.Application.DTOs.BookingDtos;
using Arenio.Application.Settings;
using Arenio.Domain.Entities;
using Arenio.Domain.Enums;
using Arenio.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Arenio.Persistence.Services
{
    public class BookingService : IBookingService
    {
        private readonly ArenioDbContext _context;
        private readonly IRedisLockService _lockService;
        private readonly IAvailabilityService _availability;
        private readonly IPricingService _pricing;
        private readonly ICurrentUserService _currentUser;

        public BookingService(
            ArenioDbContext context,
            IRedisLockService lockService,
            IAvailabilityService availability,
            IPricingService pricing,
            ICurrentUserService currentUser)
        {
            _context = context;
            _lockService = lockService;
            _availability = availability;
            _pricing = pricing;
            _currentUser = currentUser;
        }

        public async Task<BaseResponse<string?>> CreateBookingAsync(BookingCreateDto dto)
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrEmpty(userId))
                return new BaseResponse<string?>(
                    "Unauthorized",
                    HttpStatusCode.Unauthorized);

            var end = dto.StartDateTime.AddMinutes(dto.DurationMinutes);

            var lockKey = $"lock:stadium:{dto.StadiumId}:{dto.StartDateTime:yyyyMMddHHmm}";

            var locked = await _lockService.AcquireLockAsync(lockKey, TimeSpan.FromSeconds(10));

            if (!locked)
                return new BaseResponse<string?>("Slot is busy", HttpStatusCode.Conflict);

            try
            {
                var availableResponse = await _availability.IsAvailableAsync(
                    dto.StadiumId, dto.StartDateTime, end);

                if (!availableResponse.Success || availableResponse.Data == false)
                    return new BaseResponse<string?>("Not available", HttpStatusCode.BadRequest);

                using var tx = await _context.Database.BeginTransactionAsync();

                var conflict = await _context.Bookings.AnyAsync(x =>
                    x.StadiumId == dto.StadiumId &&
                    x.Status != BookingStatus.Cancelled &&
                    x.StartDateTime < end &&
                    x.EndDateTime > dto.StartDateTime);

                if (conflict)
                    return new BaseResponse<string?>("Conflict detected", HttpStatusCode.BadRequest);

                var price = await _pricing.CalculateAsync(
                    dto.StadiumId,
                    dto.StartDateTime,
                    end);

                var booking = new Booking
                {
                    StadiumId = dto.StadiumId,
                    UserId = userId,
                    StartDateTime = dto.StartDateTime,
                    EndDateTime = end,
                    TotalPrice = price,
                    Status = BookingStatus.Pending
                };

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                await tx.CommitAsync();

                // ✔ Sənin qayda: (T data, string message, statusCode)
                return new BaseResponse<string?>(
                    booking.Id.ToString(),
                    "Booking created",
                    HttpStatusCode.Created
                );
            }
            finally
            {
                await _lockService.ReleaseLockAsync(lockKey);
            }
        }

        public async Task<BaseResponse<bool>> CancelBookingAsync(Guid id)
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrEmpty(userId))
                return new BaseResponse<bool>(
                    "Unauthorized",
                    HttpStatusCode.Unauthorized);

            var booking = await _context.Bookings
                .FirstOrDefaultAsync(x => x.Id == id);

            if (booking == null)
                return new BaseResponse<bool>(
                    "Booking not found",
                    HttpStatusCode.NotFound);

            if (booking.UserId != userId)
                return new BaseResponse<bool>(
                    "You cannot cancel this booking",
                    HttpStatusCode.Forbidden);

            booking.Status = BookingStatus.Cancelled;

            await _context.SaveChangesAsync();

            return new BaseResponse<bool>(
                "Cancelled",
                true,
                HttpStatusCode.OK);
        }

        public async Task<BaseResponse<bool>> ConfirmBookingAsync(Guid id)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null)
                return new BaseResponse<bool>("Not found", HttpStatusCode.NotFound);

            booking.Status = BookingStatus.Confirmed;
            await _context.SaveChangesAsync();

            return new BaseResponse<bool>("Confirmed", true, HttpStatusCode.OK);
        }

        public async Task<BaseResponse<List<BookingDto>>> GetUserBookingsAsync(string userId)
        {
            var data = await _context.Bookings
                .Where(x => x.UserId == userId)
                .Select(x => new BookingDto
                {
                    Id = x.Id,
                    StadiumId = x.StadiumId,
                    StartDateTime = x.StartDateTime,
                    EndDateTime = x.EndDateTime,
                    Status = x.Status
                })
                .ToListAsync();

            return new BaseResponse<List<BookingDto>>(
                data,
                "Success",
                HttpStatusCode.OK
            );
        }

        public async Task<BaseResponse<BookingDto?>> GetByIdAsync(Guid id)
        {
            var data = await _context.Bookings
                .Where(x => x.Id == id)
                .Select(x => new BookingDto
                {
                    Id = x.Id,
                    StadiumId = x.StadiumId,
                    StartDateTime = x.StartDateTime,
                    EndDateTime = x.EndDateTime,
                    Status = x.Status
                })
                .FirstOrDefaultAsync();

            if (data == null)
                return new BaseResponse<BookingDto?>("Not found", HttpStatusCode.NotFound);

            return new BaseResponse<BookingDto?>(
                data,
                "Success",
                HttpStatusCode.OK
            );
        }
        public async Task<BaseResponse<List<BookingGetMyDto>>> GetMyBookingsAsync()
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrEmpty(userId))
                return new BaseResponse<List<BookingGetMyDto>>(
                    "Unauthorized",
                    HttpStatusCode.Unauthorized);

            var data = await _context.Bookings
                .Where(x => x.UserId == userId)
                .Select(x => new BookingGetMyDto
                {
                    Id = x.Id,
                    StadiumId = x.StadiumId,
                    StadiumName = x.Stadium.Name,
                    StartDateTime = x.StartDateTime,
                    EndDateTime = x.EndDateTime,
                    TotalPrice = x.TotalPrice,
                    Status = x.Status
                })
                .ToListAsync();

            return new BaseResponse<List<BookingGetMyDto>>(
                data,
                "Success",
                HttpStatusCode.OK);
        }
    }
}