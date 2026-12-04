using AutoMapper;
using Azure;
using Domain;
using Microsoft.AspNetCore.Identity;
using Repositories.RefreshTokenRepo;
using Services.DTOs.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class IdentityAuthService(UserManager<User> _userManager, 
        IMapper _mapper, SignInManager<User> _signInManager, IJwtTokenService _jwtGenerator, IRefreshTokenRepository _refreshTokenRepository)
    {
        public async Task<UserResponseDTO?> GetUserProfileAsync(Guid userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user is null) return null;

            var profile = _mapper.Map<UserResponseDTO>(user);
            profile.Email = user.Email;
            profile.Roles = (await _userManager.GetRolesAsync(user)).ToArray();
            profile.IsBlocked = user.LockoutEnd > DateTimeOffset.UtcNow;
            return profile;
        }
        
        public async Task<AuthResult> RegisterUserAsync(UserRegisterDTO userDto, string password)
        {
            var user = _mapper.Map<User>(userDto);
            IdentityResult result;
            try
            {
                result = await _userManager.CreateAsync(user, password);
            }
            catch (Exception ex)
            {

                return new AuthResult()
                {
                    Success = false,
                    Errors = ["Email already exists"]
                };
            }
            
            if (result.Succeeded)
            {
                var roleResult = await _userManager.AddToRoleAsync(user, "User");
                if (!roleResult.Succeeded)
                {
                    return new AuthResult
                    {
                        Success = false,
                        UserId = user.Id.ToString(),
                        Errors = roleResult.Errors.Select(error => error.Description).ToArray()
                    };
                }

                var token = await _jwtGenerator.GenerateTokenAsync(user);

                return new AuthResult
                {
                    Success = true,
                    Token = token.Token,
                    ExpirationTimeUtc = token.ExpirationTimeUtc,
                    UserId = user.Id.ToString(),
                    Errors = Array.Empty<string>()
                };

            }
            else
            {
                return new AuthResult
                {
                    Success = false,
                    UserId = null,
                    Errors = result.Errors.Select(e=>e.Description).ToArray()
                };
            }

        }

        public async Task<AuthResult> LoginUserAsync(UserLoginDTO userLoginDTO)
        {
            var user = await _userManager.FindByEmailAsync(userLoginDTO.Email);
            if (user is null)
                return new AuthResult
                {
                    Success = false,
                    UserId = null,
                    Errors = ["Invalid email"]
                };

            var result = await _signInManager.CheckPasswordSignInAsync(
            user,
            userLoginDTO.Password,
            lockoutOnFailure: true);

            if (result.IsLockedOut)
                return  new AuthResult
                {
                    Success = false,
                    UserId = null,
                    Errors = ["Account is locked due to multiple failed attempts."]
                };

            if (!result.Succeeded)
                return new AuthResult
                {
                    Success = false,
                    UserId = null,
                    Errors = ["Invalid email or password"]
                };

            var token = await CreateSessionAsync(user);
            
            return token;
        }

        public async Task LogoutAsync(string refreshToken)
        {
            var hashedToken = _jwtGenerator.HashRefreshToken(refreshToken);
            await _refreshTokenRepository.RevokeAsync(hashedToken);
        }

        public async Task<AuthResult> DeleteAccountAsync(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return new AuthResult
                {
                    Success = false,
                    UserId = null,
                    Errors = ["User not found"]
                };

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, password);
            if (!isPasswordValid)
                return new AuthResult
                {
                    Success = false,
                    UserId = null,
                    Errors = ["Invalid password"]
                };

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
                return new AuthResult
                {
                    Success = false,
                    UserId = null,
                    Errors = result.Errors.Select(e => e.Description).ToArray()
                };

            return new AuthResult
            {
                Success = true,
                UserId = null,
                Errors = Array.Empty<string>()
            };
        }

        public async Task<AuthResult> UpdateAccountAsync(UserUpdateDTO userUpdateDTO)
        {
            var user = await _userManager.FindByIdAsync(userUpdateDTO.Id.ToString());
            if (user is null)
            {
                return new AuthResult() { Success = false, Errors = ["User not found"] };
            }

            if (!await _userManager.CheckPasswordAsync(user, userUpdateDTO.Password))
            {
                return new AuthResult() { Success = false, Errors = ["Invalid password"] };
            }
            
            if(userUpdateDTO.NewGenre != null)
                user.FavouriteGenre = userUpdateDTO.NewGenre;
            
            if(userUpdateDTO.NewCity != null)
                user.City = userUpdateDTO.NewCity;

            if (userUpdateDTO.NewLogin != null)
                user.Login = userUpdateDTO.NewLogin;

            await _userManager.UpdateAsync(user);
            return new AuthResult
            {
                Success = true,
                UserId = user.Id.ToString(),
                Errors = Array.Empty<string>()
            };
        }

        public async Task<AuthResult> ChangePasswordAsync(UpdatePasswordDto updatePassword)
        {
            var user = await _userManager.FindByIdAsync(updatePassword.Id.ToString());
            if (user is null)
                return new AuthResult
                {
                    Success = false,
                    UserId = null,
                    Errors = ["User not found"]
                };
            var result = await _userManager.ChangePasswordAsync(user, updatePassword.OldPassword, updatePassword.NewPassword);
            if (!result.Succeeded)
            {
                return new AuthResult
                {
                    Success = false,
                    UserId = null,
                    Errors = result.Errors.Select(e => e.Description).ToArray()
                };
            }

            return new AuthResult
            {
                Success = true,
                UserId = null,
                Errors = Array.Empty<string>()
            };
        }

        private async Task<AuthResult> CreateSessionAsync(User user)
        {
            var response = await _jwtGenerator.GenerateTokenAsync(user);
            var refreshToken = _jwtGenerator.GenerateResreshToken();

            var session = new RefreshToken
            {
                TokenHash = _jwtGenerator.HashRefreshToken(refreshToken),
                UserId = user.Id,
                ExpiresAtUtc = DateTime.UtcNow.AddDays(int.Parse("7")),
                CreatedAt = DateTime.UtcNow,
                SecurityStamp = await _userManager.GetSecurityStampAsync(user)
            };
            await _refreshTokenRepository.AddAsync(session);

            response.RefreshToken = refreshToken;
            response.RefreshExpirationTimeUtc = session.ExpiresAtUtc;
            response.Success = true;
            return response;

        }

        public async Task<AuthResult?> RefreshTokenAsync(string refreshToken)
        {
            var hashedToken = _jwtGenerator.HashRefreshToken(refreshToken);
            var existingToken = await _refreshTokenRepository.GetByHashAsync(hashedToken);
            if (existingToken == null) return null;
            var user = await _userManager.FindByIdAsync(existingToken.UserId.ToString());
            if (user == null) return null;

            var stamp = await _userManager.GetSecurityStampAsync(user);
            if (stamp != existingToken.SecurityStamp) return null;

            if (await _userManager.IsLockedOutAsync(user)) return null;

            if (! await _signInManager.CanSignInAsync(user)) return null;

            var newRefreshToken = _jwtGenerator.GenerateResreshToken();
            var newHashedToken = _jwtGenerator.HashRefreshToken(newRefreshToken);

            var tokenRotated = await _refreshTokenRepository.RotateToken(hashedToken, newHashedToken);
            if (!tokenRotated) return null;


            var response = await _jwtGenerator.GenerateTokenAsync(user);
            response.RefreshToken = newRefreshToken;
            response.RefreshExpirationTimeUtc = DateTime.UtcNow.AddDays(int.Parse("7"));
            response.Success = true;
            return response;

        }
    }
}
