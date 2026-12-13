using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviesWeb.Server.Contracts.Movie;
using Services;
using Services.DTOs.Movie;
using System.Security.Claims;
using System.Text.Json;

namespace MoviesWeb.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController(MovieService movieService
        , IValidator<AddMovieContract> _addValidator,
        IValidator<UpdateMovieContract> _updateValidator,
        IMapper _mapper,
        PlanService _subscriptionService) : ControllerBase
    {
        private readonly MovieService _movieService = movieService;


        [Authorize]
        [HttpGet("{id:int:min(1)}")]
        public async Task<ActionResult<MovieResponseDTO>> GetOneAsync(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var userPlan = await _subscriptionService.GetUserSubscriptionAsync(userId);
            if(userPlan == null)
                return Unauthorized();

            var movie = await _movieService.GetMovieAsync(id, Domain.PlanTier.Premium);
            if (movie == null)
                return NotFound("No movie found");

            var canManageMovies = User.IsInRole("Admin") || User.IsInRole("Manager");
            if (!canManageMovies && userPlan.TierLevel < movie.RequiredPlanTier)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    message = $"A {movie.RequiredPlanTier} subscription is required to watch this movie."
                });
            }

            return Ok(movie);
        }
        [Authorize]
        [HttpGet("view")]
        public async Task<ActionResult<List<MovieResponseDTO>>> GetMoviesAsync([FromQuery] MovieParamsContract parameters)
        {
            var parametersDto = _mapper.Map<MovieParamsDTO>(parameters);
            parametersDto.IsPublished = true;

            
            var (items, totalCount) = await movieService.GetMoviesAsync(parametersDto, parameters.MaxPlanTier);
            var metadata = new
            {
                totalCount,
                parametersDto.Page,
                parametersDto.PageSize
            };

            Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(metadata));

            return Ok(items);

        }

        [Authorize(Roles = "Admin, Manager")]
        [HttpPost("newMovie")]
        public async Task<IActionResult> AddMovie([FromBody] AddMovieContract contract)
        {
            var valid = _addValidator.Validate(contract);
            if (!valid.IsValid) return BadRequest(valid.Errors);
            var dto = _mapper.Map<MovieCreateDTO>(contract);
            var res = await _movieService.AddMovieAsync(dto, true);
            if (!res.IsSucces) return StatusCode(500, res.Message);
            else return Ok();
        }


        [Authorize(Roles = "Admin, Manager")]
        [HttpPost("update/{id:int:min(1)}")]
        public async Task<IActionResult> Update([FromBody] UpdateMovieContract contract, [FromRoute] int id)
        {
            var valid = _updateValidator.Validate(contract);
            if (!valid.IsValid) return BadRequest(valid.Errors);
            var dto = _mapper.Map<UpdateMovieDTO>(contract);
            dto.Id = id;
            var res = await _movieService.UpdateMovieAsync(dto);
            if (!res.IsSucces) return StatusCode(500, res.Message);
            else return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("delete/{id:int:min(1)}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var res = await _movieService.DeleteMovie(id);
            if (!res.IsSucces) return StatusCode(500, res.Message);
            else return Ok();
        }


    }
}
