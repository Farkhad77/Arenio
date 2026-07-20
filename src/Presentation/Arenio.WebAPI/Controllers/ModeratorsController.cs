using Arenio.Application.Abstracts.Services;
using Arenio.Application.DTOs.RequestDtos;
using Arenio.Application.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Arenio.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModeratorsController : ControllerBase
    {
        private readonly IModeratorService _moderatorService;

        public ModeratorsController(IModeratorService moderatorService)
        {
            _moderatorService = moderatorService;
        }

        [HttpGet("owner-requests")]
        
        public async Task<IActionResult> GetPendingOwnerRequests(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _moderatorService.GetPendingOwnerRequests(pageNumber, pageSize);

            return StatusCode((int)result.StatusCode, result);
        }

        [HttpGet("owner-requests/{id:guid}")]
       
        public async Task<IActionResult> GetOwnerRequestById(Guid id)
        {
            var result = await _moderatorService.GetOwnerRequestById(id);

            return StatusCode((int)result.StatusCode, result);
        }

        [HttpPost("owner-requests/{id:guid}/approve")]
        
        public async Task<IActionResult> ApproveOwnerRequest(Guid id)
        {
            var result = await _moderatorService.ApproveOwnerRequest(id);

            return StatusCode((int)result.StatusCode, result);
        }

        [HttpPost("owner-requests/{id:guid}/reject")]
       
        public async Task<IActionResult> RejectOwnerRequest(
            Guid id,
            [FromBody] RequestRejectDto dto)
        {
            var result = await _moderatorService.RejectOwnerRequest(id, dto);

            return StatusCode((int)result.StatusCode, result);
        }
    }
}
