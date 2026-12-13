using AutoMapper;
using Domain;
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
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MovieSuggestionsController(MovieService _movieService
        , IValidator<AddMovieContract> _addValidator,
        IValidator<UpdateMovieContract> _updateValidator,
        IMapper _mapper, PlanService _subscriptionService) : ControllerBase
    {
        [Authorize(Policy = "PublishPolicy")]
        [HttpGet("view")]
        public async Task<ActionResult<List<MovieResponseDTO>>> GetSuggestionsAsync([FromQuery] MovieParamsContract parameters)
        {
            if (!CanManageUnpublishedMovies() || parameters.IsPublished is null)
                parameters.IsPublished = true;

            var parametersDto = _mapper.Map<MovieParamsDTO>(parameters);

            var (items, totalCount) = await _movieService.GetMoviesAsync(parametersDto);
            var metadata = new
            {
                totalCount,
                parametersDto.Page,
                parametersDto.PageSize
            };

            Response.Headers["X-Pagination"] = JsonSerializer.Serialize(metadata);

            return Ok(items);

        }


        [Authorize(Policy = "PublishPolicy")]
        [HttpPost("publish/{id:int:min(1)}")]
        public async Task<IActionResult> PublishMovie([FromRoute] int id)
        {
            if (await _movieService.GetMovieAsync(id, Domain.PlanTier.Premium) is null)
                return NotFound("No movie found");

            var res = await _movieService.PublishMovie(id);
            if (!res.IsSucces) return StatusCode(500, res.Message);
            else return Ok();
        }

        [Authorize(Policy = "UserPolicy")]
        [HttpPost("newMovie")]
        public async Task<IActionResult> AddMovie([FromBody] AddMovieContract contract)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var userPlan = await _subscriptionService.GetUserSubscriptionAsync(userId);
            if (userPlan == null)
                return Unauthorized();

            if (userPlan.TierLevel < PlanTier.Premium)
            {
                return StatusCode(403, new
                {
                    message = "Make movie suggestions can only users with premium"
                });
            }

            var valid = _addValidator.Validate(contract);
            if (!valid.IsValid) return BadRequest(valid.Errors);
            var dto = _mapper.Map<MovieCreateDTO>(contract);
            dto.RequiredPlanTier = PlanTier.Free;
            var res = await _movieService.AddMovieAsync(dto);
            if (!res.IsSucces) return StatusCode(500, res.Message);
            else return Ok();
        }


        private bool CanManageUnpublishedMovies() =>
           User.IsInRole("Admin") || User.IsInRole("Manager");
    }
}
