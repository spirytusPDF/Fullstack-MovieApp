using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTOs.User
{
    public class UserParamsDTO
    {
        public string? Login { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
        public string? Sort { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
