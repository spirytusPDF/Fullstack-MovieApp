using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MoviesWeb.Server.Contracts.User;
using Services;
using Services.DTOs.User;
using System.Text.Json;

namespace MoviesWeb.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="Admin")]
    public class UsersController(IMapper _mapper, UserService _userService) : ControllerBase
    {
        
        [HttpGet("users")]
        public async Task<ActionResult<List<UserResponseDTO>>> GetUsersAsync([FromQuery] UserParamsContract userParams)
        {
            var parametersDto = _mapper.Map<UserParamsDTO>(userParams);
            var (items, totalCount) = await _userService.GetUsersAsync(parametersDto);
            var metadata = new
            {
                totalCount,
                parametersDto.Page,
                parametersDto.PageSize
            };

            Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(metadata));

            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponseDTO>> GetUserAsync(string id)
        {
            var user = await _userService.GetUserAsync(id);
            if(user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpPut("role")]
        public async Task<IActionResult> AssignRoleAsync([FromQuery] string id, [FromQuery] string role)
        {
            var result = await _userService.AssignRoleAsync(id, role);
            if(result.IsSucces) return Ok();
            else return BadRequest();
        }
        [HttpPut("roleRemove")]
        public async Task<IActionResult> RemoveRoleAsync([FromQuery] string id)
        {
            var result = await _userService.RemoveRoleAsync(id);
            if (result.IsSucces) return Ok();
            else return BadRequest();
        }

        [HttpPut("block")]
        public async Task<IActionResult> BlockUser([FromQuery] string id)
        {
            var result = await _userService.BlockUserAsync(id);
            if (result.IsSucces) return Ok();
            else return BadRequest();
        }
        [HttpPut("unblock")]
        public async Task<IActionResult> UnblockUser([FromQuery] string id)
        {
            var result = await _userService.UnblockUserAsync(id);
            if (result.IsSucces) return Ok();
            else return BadRequest();
        }
    }
}
