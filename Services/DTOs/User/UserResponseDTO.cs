using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTOs.User
{
    public class UserResponseDTO
    {
        public Guid Id { get; set; }
        public string Login { get; set; }
        public string UserName { get; set; }
        public string Surname { get; set; }
        public string? Email { get; set; }
        public string? City { get; set; }
        public string? FavouriteGenre { get; set; }
        public string[] Roles { get; set; } = Array.Empty<string>();
        public bool IsBlocked { get; set; }
    }
}
