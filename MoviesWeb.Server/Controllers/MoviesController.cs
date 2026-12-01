using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviesWeb.Server.Contracts;
using Services;
using Services.DTOs.Movie;
using System.Text.Json;

namespace MoviesWeb.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController(MovieService movieService
        , IValidator<AddMovieContract> _addValidator,
        IValidator<UpdateMovieContract> _updateValidator,
        IMapper _mapper) : ControllerBase
    {
        private readonly MovieService _movieService = movieService;


        [Authorize]
        [HttpGet("{id:int:min(1)}")]
        public async Task<ActionResult<MovieResponseDTO>> GetOneAsync(int id)
        {
            var movie = await _movieService.GetMovieAsync(id);
            if (movie == null || (!movie.IsPublished && !CanManageUnpublishedMovies()))
                return NotFound("No movie found");
            else return Ok(movie);
        }
        [Authorize]
        [HttpGet("view")]
        public async Task<ActionResult<List<MovieResponseDTO>>> GetMoviesAsync([FromQuery] MovieParamsContract parameters)
        {
            if (!CanManageUnpublishedMovies() || parameters.IsPublished is null)
                parameters.IsPublished = true;

            var parametersDto = _mapper.Map<MovieParamsDTO>(parameters);

            var (items, totalCount) = await movieService.GetMoviesAsync(parametersDto);
            var metadata = new
            {
                totalCount,
                parametersDto.Page,
                parametersDto.PageSize
            };

            Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(metadata));

            return Ok(items);

        }

        [Authorize]
        [HttpPost("newMovie")]
        public async Task<IActionResult> AddMovie([FromBody]AddMovieContract contract)
        {
            var valid = _addValidator.Validate(contract);
            if(!valid.IsValid) return BadRequest(valid.Errors);
            var dto = _mapper.Map<MovieCreateDTO>(contract);
            var res = await _movieService.AddMovieAsync(dto);
            if (!res.IsSucces ) return StatusCode(500,res.Message);
            else return Ok();
        }
        [Authorize(Roles = "Admin, Manager")]
        [HttpPost("publish/{id:int:min(1)}")]
        public async Task<IActionResult> PublishMovie([FromRoute] int id)
        {
            if (await _movieService.GetMovieAsync(id) is null)
                return NotFound("No movie found");

            var res = await _movieService.PublishMovie(id);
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

        private bool CanManageUnpublishedMovies() =>
            User.IsInRole("Admin") || User.IsInRole("Manager");
    }
}
