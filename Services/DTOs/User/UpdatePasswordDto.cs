using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTOs.User
{
    public class UpdatePasswordDto
    {
        public Guid Id { get; set; }
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
