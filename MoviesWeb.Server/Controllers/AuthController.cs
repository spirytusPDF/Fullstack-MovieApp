using AutoMapper;
using Domain;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviesWeb.Server.Contracts.User;
using Services;
using Services.DTOs.User;
using System.Security.Claims;

namespace MoviesWeb.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IValidator<UserRegisterContract> _registerValidator,
        IValidator<UserLoginContract> _loginValidator,
        IMapper _mapper,IdentityAuthService _authService) : ControllerBase
        
    {
        

        [HttpPost("signup")]

        public async Task<IActionResult> Register([FromBody] UserRegisterContract registerContract)
        {
            var validationresult = _registerValidator.Validate(registerContract);
            if (!validationresult.IsValid) return BadRequest(new { errors = validationresult.Errors });

            var user = _mapper.Map<UserRegisterDTO>(registerContract);
            var result = await _authService.RegisterUserAsync(user, registerContract.Password);
            if (!result.Success)
                return BadRequest(new { errors = result.Errors });
            return Ok(new { token = result.Token, expTime = result.ExpirationTimeUtc });
        }

        [HttpPost("login")]
        public async Task<IActionResult> SignIn(UserLoginContract loginContract)
        {
            var validationresult = _loginValidator.Validate(loginContract);
            if (!validationresult.IsValid) return BadRequest(new { errors = validationresult.Errors });
            var user = _mapper.Map<UserLoginDTO>(loginContract);

            var result = await _authService.LoginUserAsync(user);
            if (!result.Success)
                return Unauthorized(new { errors = result.Errors });

            return Ok(new { token = result.Token, expTime = result.ExpirationTimeUtc, refreshToken = result.RefreshToken, refreshExpiration = result.RefreshExpirationTimeUtc });
        }
        
        [HttpPost("logout")]
        public async Task<IActionResult> LogOut([FromBody] RefreshTokenRequest data, [FromServices] IValidator<RefreshTokenRequest> validator)
        {
            var validationresult = validator.Validate(data);
            if (!validationresult.IsValid) return BadRequest(new { errors = validationresult.Errors });
            await _authService.LogoutAsync(data.RefreshToken);
            
            return Ok();
        }

        [AllowAnonymous]
        [HttpPost("refresh-token")]

        public async Task<ActionResult<AuthResult>> RefreshToken([FromBody] RefreshTokenRequest data, [FromServices] IValidator<RefreshTokenRequest> validator)
        {
            var validationresult = validator.Validate(data);
            if (!validationresult.IsValid) return BadRequest(new { errors = validationresult.Errors });
           
            var result = await _authService.RefreshTokenAsync(data.RefreshToken);
            if (result == null )
                return Unauthorized();
            if (!result.Success)
                return Unauthorized(new { errors = result.Errors });

            
            return Ok(new { token = result.Token, expTime = result.ExpirationTimeUtc, refreshToken = result.RefreshToken, refreshExpiration = result.RefreshExpirationTimeUtc });
        }
        

        
    }
}
