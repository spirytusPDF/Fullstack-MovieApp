using AutoMapper;
using Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Services.DTOs.User;
using System.Collections.Generic;

namespace Services
{
    public class UserService(UserManager<User> _userManager, IMapper _mapper)
    {
        public async Task<Tuple<List<UserResponseDTO>, int>> GetUsersAsync(UserParamsDTO paramsDTO)
        {
            if (paramsDTO.Page <= 0) paramsDTO.Page = 1;
            if (paramsDTO.PageSize <= 0) paramsDTO.PageSize = 10;
            if (string.IsNullOrEmpty(paramsDTO.Sort)) paramsDTO.Sort = string.Empty;

            var query = _userManager.Users.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(paramsDTO.Role))
            {
                var roleUsers = await _userManager.GetUsersInRoleAsync(paramsDTO.Role);
                var roleUserIds = roleUsers.Select(user => user.Id).ToArray();
                query = query.Where(user => roleUserIds.Contains(user.Id));
            }
            if (!string.IsNullOrWhiteSpace(paramsDTO.Email))
            {
                var normalizedEmail = _userManager.NormalizeEmail(paramsDTO.Email.Trim());
                query = query.Where(u => u.NormalizedEmail != null &&
                                         u.NormalizedEmail.Contains(normalizedEmail));
            }
            if (!string.IsNullOrWhiteSpace(paramsDTO.Login))
            {
                var normalizedUserName = _userManager.NormalizeName(paramsDTO.Login.Trim());
                query = query.Where(u => u.Login != null &&
                                         u.Login.Contains(normalizedUserName));
            }
            query = (paramsDTO.Sort?.ToLowerInvariant()) switch
            {
                ("email") => query.OrderBy(u => u.Email),
                ("username") => query.OrderBy(u => u.UserName),
                (_) => query.OrderBy(u => u.Id),
                
            };

            var totalItems = await query.CountAsync();

            var users = await query
            .Skip((paramsDTO.Page - 1) * paramsDTO.PageSize)
            .Take(paramsDTO.PageSize)
            .ToListAsync();

            var items = new List<UserResponseDTO>(users.Count);
            foreach (var user in users)
            {
                items.Add(await ToResponseAsync(user));
            }

            return new (items, totalItems);
        }

        public async Task<UserResponseDTO?> GetUserAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return null;
            return await ToResponseAsync(user);
        }

        public async Task<Result> AssignRoleAsync(string id, string role)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return new Result() { IsSucces=false, Message="User not found" };
            if (role is not ("Manager" or "Admin"))
                return new Result() { IsSucces = false, Message = "Role is invalid" };

            if (await _userManager.IsInRoleAsync(user, role))
                return new Result() { IsSucces = true, Message = "" };

            var result = await _userManager.AddToRoleAsync(user, role);
            if(!result.Succeeded)
                return new Result() { IsSucces = false, Message = string.Join(" ", result.Errors.Select(error => error.Description)) };

            return new Result() { IsSucces = true, Message = "" };
        }
        public async Task<Result> RemoveRoleAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return new Result() { IsSucces = false, Message = "User not found" };
            var roles = await _userManager.GetRolesAsync(user);
            var elevatedRoles = roles.Where(role => role != "User").ToArray();
            if (elevatedRoles.Length > 0)
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, elevatedRoles);
                if (!removeResult.Succeeded)
                    return new Result() { IsSucces = false, Message = string.Join(" ", removeResult.Errors.Select(error => error.Description)) };
            }

            if (await _userManager.IsInRoleAsync(user, "User"))
                return new Result() { IsSucces = true, Message = "" };

            var result = await _userManager.AddToRoleAsync(user, "User");
            if (!result.Succeeded)
                return new Result() { IsSucces = false, Message = string.Join(" ", result.Errors.Select(error => error.Description)) };

            return new Result() { IsSucces = true, Message = "" };
        }

        public async Task<Result> BlockUserAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return new Result() { IsSucces = false, Message = "User not found" };

            var result = await _userManager.SetLockoutEnabledAsync(user, true);
            if (!result.Succeeded)
                return new Result() { IsSucces = false, Message = string.Join(" ", result.Errors.Select(error => error.Description)) };

            result = await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            if (!result.Succeeded)
                return new Result() { IsSucces = false, Message = string.Join(" ", result.Errors.Select(error => error.Description)) };

            return new Result() { IsSucces = true, Message = "" };
        }

        public async Task<Result> UnblockUserAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return new Result() { IsSucces = false, Message = "User not found" };

            var result = await _userManager.SetLockoutEndDateAsync(user, null);
            if (!result.Succeeded)
                return new Result() { IsSucces = false, Message = string.Join(" ", result.Errors.Select(error => error.Description)) };

            result = await _userManager.ResetAccessFailedCountAsync(user);
            if (!result.Succeeded)
                return new Result() { IsSucces = false, Message = string.Join(" ", result.Errors.Select(error => error.Description)) };

            return new Result() { IsSucces = true, Message = "" };
        }

        private async Task<UserResponseDTO> ToResponseAsync(User user)
        {
            var response = _mapper.Map<UserResponseDTO>(user);
            response.Email = user.Email;
            response.Roles = (await _userManager.GetRolesAsync(user)).ToArray();
            response.IsBlocked = user.LockoutEnd > DateTimeOffset.UtcNow;
            return response;
        }
    }
}
