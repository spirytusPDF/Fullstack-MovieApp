using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace MoviesWeb.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TmdbController(TmdbService _tmdbService) : ControllerBase
    {
        [Authorize]
        [HttpGet("{id:int:min(1)}")]
        public async Task<ActionResult<TmdbMovieSummary>> GetOneAsync(int id)
        {
            var movie = await _tmdbService.GetOneAsync(id);
            if (movie == null)
                return NotFound("No tmdb movie found");
            else return Ok(movie);
        }
        [Authorize]
        [HttpGet("view")]
        public async Task<ActionResult<TmdbMovieListResponse>> GetTmdbAsync([FromQuery] string name)
        {
            var items = await _tmdbService.SearchMoviesAsync(name);
            return Ok(items);

        }
        [Authorize]
        [HttpPost("newTmdb")]
        public async Task<IActionResult> AddTmdb(int id)
        {
            var res = await _tmdbService.AddTmdbSuggestion(id);
            if (!res.IsSucces) return StatusCode(500, res.Message);
            else return Ok();
        }
    }
}
