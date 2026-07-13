using Arenio.Application.Abstracts.Services;
using Arenio.Application.DTOs.BookingDtos;
using Arenio.Application.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Arenio.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(BookingCreateDto dto)
        {
            var result = await _bookingService.CreateBookingAsync(dto);

            return StatusCode((int)result.StatusCode, result);
        }

        [HttpPost("cancel/{id}")]
        public async Task<IActionResult> Cancel(Guid id)
        {
            var result = await _bookingService.CancelBookingAsync(id);
            return Ok(result);
        }

        [HttpPost("confirm/{id}")]
        [Authorize (Policy = Permissions.Booking.Approve)]
        public async Task<IActionResult> Confirm(Guid id)
        {
            var result = await _bookingService.ConfirmBookingAsync(id);
            return Ok(result);
        }

        [HttpGet("user/{userId}")]
        [Authorize(Policy = Permissions.Booking.GetUserBookings)]
        public async Task<IActionResult> GetUserBookings(string userId)
        {
            var result = await _bookingService.GetUserBookingsAsync(userId);
            return Ok(result);
        }
        [Authorize(Policy = Permissions.Booking.GetById)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _bookingService.GetByIdAsync(id);
            return StatusCode((int)result.StatusCode, result);
        }

        [Authorize]
        [HttpGet("my-bookings")]
        public async Task<IActionResult> GetMyBookings()
        {
            var result = await _bookingService.GetMyBookingsAsync();
            return StatusCode((int)result.StatusCode, result);
        }

    }
}
