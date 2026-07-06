using Arenio.Application.Abstracts.Services;
using Arenio.Application.DTOs.StadiumDtos;
using Arenio.Application.Settings;
using Arenio.Domain.Entities;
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
    public class StadiumService : IStadiumService
    {
        private readonly ICurrentUserService _currentUser;
        private readonly ArenioDbContext _context;
        public StadiumService(
            ArenioDbContext context,
            ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }
        public async Task<BaseResponse<string?>> CreateStadium(StadiumCreateDto dto)
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrEmpty(userId))
                return new BaseResponse<string?>("Unauthorized", HttpStatusCode.Unauthorized);

            var ownerProfile = await _context.StadiumOwnerProfiles
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (ownerProfile == null)
                return new BaseResponse<string?>(
                    "Owner profile not found",
                    HttpStatusCode.NotFound);

            var stadium = new Stadium
            {
                Name = dto.Name,
                Description = dto.Description,
                City = dto.City,
                Address = dto.Address,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                PricePerHour = dto.PricePerHour,
                Size = dto.Size,
                SurfaceType = dto.SurfaceType,
                OpenTime = dto.OpenTime,
                CloseTime = dto.CloseTime,
                MinBookingMinutes = dto.MinBookingMinutes,
                MaxBookingMinutes = dto.MaxBookingMinutes,
                StadiumOwnerProfileId = ownerProfile.Id
            };

            _context.Stadiums.Add(stadium);

            await _context.SaveChangesAsync();

            return new BaseResponse<string?>(
                stadium.Id.ToString(),
                "Stadium created successfully",
                HttpStatusCode.Created);
        }

        public async Task<BaseResponse<string?>> DeleteStadium(StadiumDeleteDto dto)
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrEmpty(userId))
                return new BaseResponse<string?>(
                    "Unauthorized",
                    HttpStatusCode.Unauthorized);

            var stadium = await _context.Stadiums
                .Include(x => x.StadiumOwnerProfile)
                .FirstOrDefaultAsync(x => x.Id == dto.StadiumId);

            if (stadium == null)
                return new BaseResponse<string?>(
                    "Stadium not found",
                    HttpStatusCode.NotFound);

            if (stadium.StadiumOwnerProfile.UserId != userId)
                return new BaseResponse<string?>(
                    "You cannot delete this stadium",
                    HttpStatusCode.Forbidden);

            _context.Stadiums.Remove(stadium);

            await _context.SaveChangesAsync();

            return new BaseResponse<string?>(
                "Stadium deleted successfully",
                true,
                HttpStatusCode.OK);
        }

        public async Task<BaseResponse<string?>> UpdateStadiumAsync(StadiumUpdateDto dto)
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrEmpty(userId))
                return new BaseResponse<string?>(
                    "Unauthorized",
                    HttpStatusCode.Unauthorized);

            var stadium = await _context.Stadiums
                .Include(x => x.StadiumOwnerProfile)
                .FirstOrDefaultAsync(x => x.Id == dto.StadiumId);

            if (stadium == null)
                return new BaseResponse<string?>(
                    "Stadium not found",
                    HttpStatusCode.NotFound);

            if (stadium.StadiumOwnerProfile.UserId != userId)
                return new BaseResponse<string?>(
                    "You cannot update this stadium",
                    HttpStatusCode.Forbidden);

            stadium.Name = dto.Name;
            stadium.Description = dto.Description;
            stadium.City = dto.City;
            stadium.Address = dto.Address;
            stadium.Latitude = dto.Latitude;
            stadium.Longitude = dto.Longitude;
            stadium.PricePerHour = dto.PricePerHour;
            stadium.Size = dto.Size;
            stadium.SurfaceType = dto.SurfaceType;
            stadium.OpenTime = dto.OpenTime;
            stadium.CloseTime = dto.CloseTime;
            stadium.MinBookingMinutes = dto.MinBookingMinutes;
            stadium.MaxBookingMinutes = dto.MaxBookingMinutes;

            await _context.SaveChangesAsync();

            return new BaseResponse<string?>(
                "Stadium updated successfully",
                true,
                HttpStatusCode.OK);
        }
    }
}
