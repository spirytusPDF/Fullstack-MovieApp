using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviesWeb.Server.Contracts.User;
using Serilog;
using Services;
using Services.DTOs.User;
using System.Security.Claims;

namespace MoviesWeb.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController(IdentityAuthService _identityAuthService, IMapper _mapper) : ControllerBase
    {
        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<UserResponseDTO>> GetCurrentUser()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            if (!Guid.TryParse(userId, out var parsedUserId))
                return Unauthorized();

            var profile = await _identityAuthService.GetUserProfileAsync(parsedUserId);
            return profile is null ? NotFound() : Ok(profile);
        }

        [Authorize]
        [HttpPut("newpassword")]
        public async Task<IActionResult> ChangePassword([FromBody] UpdatePasswordContract updatePassword, [FromServices] IValidator<UpdatePasswordContract> validator)
        {
            var validationresult = validator.Validate(updatePassword);
            if (!validationresult.IsValid)
            {
                Log.Warning("Validation didn't pass");
                return BadRequest(new { errors = validationresult.Errors });
            }

            var user = _mapper.Map<UpdatePasswordDto>(updatePassword);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            if (!Guid.TryParse(userId, out var parsedUserId))
            {
                Log.Warning("Guid is not right formed");
                return Unauthorized();
            }

            user.Id = parsedUserId;
            var result = await _identityAuthService.ChangePasswordAsync(user);
            if (!result.Success)
            {
                Log.Warning("Could't change password on service level");
                return BadRequest(new { errors = result.Errors });
            }


            return Ok();
        }

        [Authorize]
        [HttpPut("update")]
        public async Task<IActionResult> UpdateAccount(UserUpdateContract userUpdateContract, [FromServices] IValidator<UserUpdateContract> _updateValidator)
        {
            var validationresult = _updateValidator.Validate(userUpdateContract);
            if (!validationresult.IsValid) return BadRequest(new { errors = validationresult.Errors });
            var user = _mapper.Map<UserUpdateDTO>(userUpdateContract);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            if (!Guid.TryParse(userId, out var parsedUserId))
                return Unauthorized();
            user.Id = parsedUserId;

            var result = await _identityAuthService.UpdateAccountAsync(user);
            if (!result.Success)
                return BadRequest(new { errors = result.Errors });

            return Ok();
        }

        [Authorize]
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteAccount([FromBody] UserLoginContract dto, [FromServices] IValidator<UserLoginContract> _loginValidator)
        {
            var validationresult = _loginValidator.Validate(dto);
            if (!validationresult.IsValid) return BadRequest(new { errors = validationresult.Errors });
            var user = _mapper.Map<UserLoginDTO>(dto);
            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(userEmail))
                return Unauthorized();

            var result = await _identityAuthService.DeleteAccountAsync(dto.Email, dto.Password);
            if (!result.Success)
                return BadRequest(new { errors = result.Errors });

            return Ok();
        }
    }
}
