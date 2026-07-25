using Arenio.Application.Abstracts.Extensions;
using Arenio.Application.Abstracts.Repositories;
using Arenio.Application.Abstracts.Services;
using Arenio.Application.DTOs.BookingDtos;
using Arenio.Application.DTOs.StadiumDtos;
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
    public class StadiumService : IStadiumService
    {
        private readonly ICurrentUserService _currentUser;
        private readonly ArenioDbContext _context;
        private readonly IStadiumRepository _stadiumRepository;
        private readonly IRedisCacheService _redisCacheService;
        private readonly IElasticSearchService _elasticSearchService;
        public StadiumService(
            ArenioDbContext context,
            ICurrentUserService currentUser, IStadiumRepository stadiumRepository,
        IRedisCacheService redisCacheService, IElasticSearchService elasticSearchService)
        {
            _context = context;
            _currentUser = currentUser;
            _stadiumRepository = stadiumRepository;
            _redisCacheService = redisCacheService;
            _elasticSearchService = elasticSearchService;
        }
        public async Task<BaseResponse<string?>> CreateStadium(StadiumCreateDto dto)
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrEmpty(userId))
                return new BaseResponse<string?>(
                    "Unauthorized",
                    HttpStatusCode.Unauthorized);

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

                StadiumOwnerProfileId = ownerProfile.Id,

                IsActive = false,
                VerificationStatus = StadiumVerificationStatus.Pending
            };

            _context.Stadiums.Add(stadium);
            await _context.SaveChangesAsync();
            await _elasticSearchService.IndexStadiumAsync(stadium);
            

            return new BaseResponse<string?>(
                stadium.Id.ToString(),
                "Stadium submitted for verification.",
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
        public async Task<BaseResponse<string?>> ActivateStadiumAsync(StadiumActivateDto dto)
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
                    "Stadium not found.",
                    HttpStatusCode.NotFound);

            if (stadium.StadiumOwnerProfile.UserId != userId)
                return new BaseResponse<string?>(
                    "You do not own this stadium.",
                    HttpStatusCode.Forbidden);

            if (stadium.VerificationStatus != StadiumVerificationStatus.Verified)
                return new BaseResponse<string?>(
                    "Stadium has not been verified yet.",
                    HttpStatusCode.BadRequest);

            if (stadium.IsActive)
                return new BaseResponse<string?>(
                    "Stadium is already active.",
                    HttpStatusCode.BadRequest);

            stadium.IsActive = true;

            await _context.SaveChangesAsync();

            return new BaseResponse<string?>(
                "Stadium activated successfully.",
                true,
                HttpStatusCode.OK);
        }
        public async Task<BaseResponse<string?>> DeActivateStadiumAsync(StadiumDeactivateDto dto)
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
                    "Stadium not found.",
                    HttpStatusCode.NotFound);

            if (stadium.StadiumOwnerProfile.UserId != userId)
                return new BaseResponse<string?>(
                    "You do not own this stadium.",
                    HttpStatusCode.Forbidden);

            if (!stadium.IsActive)
                return new BaseResponse<string?>(
                    "Stadium is already inactive.",
                    HttpStatusCode.BadRequest);

            stadium.IsActive = false;

            await _context.SaveChangesAsync();

            return new BaseResponse<string?>(
                "Stadium deactivated successfully.",
                true,
                HttpStatusCode.OK);
        }
        public async Task<BaseResponse<string?>> VerifyStadiumAsync(StadiumVerifyDto dto)
        {
            var stadium = await _context.Stadiums
                .FirstOrDefaultAsync(x => x.Id == dto.StadiumId);

            if (stadium == null)
            {
                return new BaseResponse<string?>(
                    "Stadium not found.",
                    HttpStatusCode.NotFound);
            }

            if (stadium.VerificationStatus != StadiumVerificationStatus.Pending)
            {
                return new BaseResponse<string?>(
                    "This stadium has already been reviewed.",
                    HttpStatusCode.BadRequest);
            }

            if (dto.VerificationStatus == StadiumVerificationStatus.Pending)
            {
                return new BaseResponse<string?>(
                    "Invalid verification status.",
                    HttpStatusCode.BadRequest);
            }

            stadium.VerificationStatus = dto.VerificationStatus;

            if (dto.VerificationStatus == StadiumVerificationStatus.Rejected)
            {
                stadium.IsActive = false;
            }

            await _context.SaveChangesAsync();

            var message = dto.VerificationStatus == StadiumVerificationStatus.Verified
                ? "Stadium verified successfully."
                : "Stadium rejected successfully.";

            return new BaseResponse<string?>(
                message,
                true,
                HttpStatusCode.OK);
        }
        public async Task<PagedResult<ViewStadiumDto>> ViewAsync(
        PaginationRequest request,
        CancellationToken cancellationToken)
        {
            var cacheKey = $"stadiums:view:{request.PageNumber}:{request.PageSize}";

            var cached = await _redisCacheService
                .GetAsync<PagedResult<ViewStadiumDto>>(cacheKey);

            if (cached is not null)
                return cached;

            var query = _stadiumRepository
                .GetAll()
                .AsNoTracking()
               .Where(x =>
               x.IsActive &&
               x.VerificationStatus == StadiumVerificationStatus.Verified);

            var result = await query
                .OrderBy(x => x.Name)
                .Select(x => new ViewStadiumDto
                {
                    Id = x.Id,
                    Name = x.Name,
                   
                    City = x.City,
                    Address = x.Address,
                    PricePerHour = x.PricePerHour,
                    Size = x.Size,
                  
                })
                .ToPagedResultAsync(request, cancellationToken);

            await _redisCacheService.SetAsync(
                cacheKey,
                result,
                TimeSpan.FromMinutes(10));

            return result;
        }
        public async Task<BaseResponse<StadiumGetByIdDto?>> GetById(Guid stadiumId)
        {
            var stadium = await _context.Stadiums
                .FirstOrDefaultAsync(x => x.Id == stadiumId);

            if (stadium == null)
            {
                return new BaseResponse<StadiumGetByIdDto?>(
                    "Stadium not found",
                    HttpStatusCode.NotFound);
            }

            var dto = new StadiumGetByIdDto
            {
                StadiumOwnerProfileId = stadium.StadiumOwnerProfileId,

                Name = stadium.Name,
                Description = stadium.Description,
                City = stadium.City,
                Address = stadium.Address,
                Latitude = stadium.Latitude,
                Longitude = stadium.Longitude,
                PricePerHour = stadium.PricePerHour,
                Size = stadium.Size,
                SurfaceType = stadium.SurfaceType,
                OpenTime = stadium.OpenTime,
                CloseTime = stadium.CloseTime,
                MinBookingMinutes = stadium.MinBookingMinutes,
                MaxBookingMinutes = stadium.MaxBookingMinutes
            };

            return new BaseResponse<StadiumGetByIdDto?>(
                dto,
                "Stadium details retrieved successfully.",
                HttpStatusCode.OK);
        }
        public async Task<BaseResponse<List<StadiumViewDetailDto>>> GetByUserId(string userId)
        {
            var ownerProfile = await _context.StadiumOwnerProfiles
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (ownerProfile == null)
            {
                return new BaseResponse<List<StadiumViewDetailDto>>(
                    "Owner profile not found",
                    HttpStatusCode.NotFound);
            }

            var stadiums = await _context.Stadiums
                .Where(x => x.StadiumOwnerProfileId == ownerProfile.Id)
                .Select(x => new StadiumViewDetailDto
                {
                    Name = x.Name,
                    Description = x.Description,
                    City = x.City,
                    Address = x.Address,
                    Latitude = x.Latitude,
                    Longitude = x.Longitude,
                    PricePerHour = x.PricePerHour,
                    Size = x.Size,
                    SurfaceType = x.SurfaceType,
                    OpenTime = x.OpenTime,
                    CloseTime = x.CloseTime,
                    MinBookingMinutes = x.MinBookingMinutes,
                    MaxBookingMinutes = x.MaxBookingMinutes
                })
                .ToListAsync();

            return new BaseResponse<List<StadiumViewDetailDto>>(
                stadiums, "Stadiums retrieved successfully.",
                HttpStatusCode.OK);
        }
        public async Task<BaseResponse<List<StadiumViewDetailDto>>> GetMyStadiums()
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrEmpty(userId))
            {
                return new BaseResponse<List<StadiumViewDetailDto>>(
                    "Unauthorized",
                    HttpStatusCode.Unauthorized);
            }

            var ownerProfile = await _context.StadiumOwnerProfiles
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (ownerProfile == null)
            {
                return new BaseResponse<List<StadiumViewDetailDto>>(
                    "Owner profile not found",
                    HttpStatusCode.NotFound);
            }

            var stadiums = await _context.Stadiums
                .Where(x => x.StadiumOwnerProfileId == ownerProfile.Id)
                .Select(x => new StadiumViewDetailDto
                {
                    Name = x.Name,
                    Description = x.Description,
                    City = x.City,
                    Address = x.Address,
                    Latitude = x.Latitude,
                    Longitude = x.Longitude,
                    PricePerHour = x.PricePerHour,
                    Size = x.Size,
                    SurfaceType = x.SurfaceType,
                    OpenTime = x.OpenTime,
                    CloseTime = x.CloseTime,
                    MinBookingMinutes = x.MinBookingMinutes,
                    MaxBookingMinutes = x.MaxBookingMinutes
                })
                .ToListAsync();

            return new BaseResponse<List<StadiumViewDetailDto>>(
                stadiums, "Owners stadiums retrieved successfully.",
                HttpStatusCode.OK);
        }
        public async Task<BaseResponse<PagedResult<BookingOwnerDto>>> GetMyStadiumBookingsAsync(
        BookingOwnerFilterDto filter)
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrEmpty(userId))
                return new BaseResponse<PagedResult<BookingOwnerDto>>(
                    "Unauthorized",
                    HttpStatusCode.Unauthorized);

            var ownerProfile = await _context.StadiumOwnerProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (ownerProfile == null)
                return new BaseResponse<PagedResult<BookingOwnerDto>>(
                    "Owner profile not found",
                    HttpStatusCode.NotFound);

            var query = _context.Bookings
                .AsNoTracking()
                .Include(x => x.User)
                .Include(x => x.Stadium)
                .Where(x => x.Stadium.StadiumOwnerProfileId == ownerProfile.Id);

            if (filter.StadiumId.HasValue)
                query = query.Where(x => x.StadiumId == filter.StadiumId.Value);

            if (filter.Status.HasValue)
                query = query.Where(x => x.Status == filter.Status.Value);

            if (filter.FromDate.HasValue)
                query = query.Where(x => x.StartDateTime >= filter.FromDate.Value);

            if (filter.ToDate.HasValue)
                query = query.Where(x => x.EndDateTime <= filter.ToDate.Value);

            var pagination = new PaginationRequest
            {
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize
            };

            var bookings = await query
                .OrderByDescending(x => x.StartDateTime)
                .Select(x => new BookingOwnerDto
                {
                    BookingId = x.Id,
                    StadiumId = x.StadiumId,
                    StadiumName = x.Stadium.Name,
                    CustomerId = x.UserId,
                    CustomerName = x.User.FullName,
                    StartDateTime = x.StartDateTime,
                    EndDateTime = x.EndDateTime,
                    TotalPrice = x.TotalPrice,
                    Status = x.Status
                })
                .ToPagedResultAsync(pagination);

            return new BaseResponse<PagedResult<BookingOwnerDto>>(
                bookings,
                "Bookings retrieved successfully.",
                HttpStatusCode.OK);
        }

    }
   
}
