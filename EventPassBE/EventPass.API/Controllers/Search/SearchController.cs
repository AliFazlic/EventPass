using EventPass.Application.Queries.Search.GetSearchSuggestions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace EventPass.API.Controllers.Search
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchController : ControllerBase
    {
        IMediator _mediator;

        public SearchController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [EnableRateLimiting("public")]
        [HttpGet("suggestions")]

        public async Task<IActionResult> GetSuggestions([FromQuery] string term, CancellationToken ct)
        {

            var results = await _mediator.Send(new GetSearchSuggestionsQuery { SearchTerm = term }, ct);
            return Ok(results);
        }
    }
}
