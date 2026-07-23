using Arenio.Application.Abstracts.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Arenio.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchController : ControllerBase
    {
        private readonly IElasticSearchService _elasticSearchService;
        public SearchController(IElasticSearchService elasticSearchService)
        {
            _elasticSearchService = elasticSearchService;
                
        }
        [HttpGet("search")]
        public async Task<IActionResult> Search(string q)
        {
            var result = await _elasticSearchService.SearchAsync(q);

            return Ok(result);
        }
    }
}
