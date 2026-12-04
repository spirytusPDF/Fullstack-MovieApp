using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class AuthResult
    {
        public bool Success { get; set; }
        public string? UserId {  get; set; }
        public string? Token {  get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshExpirationTimeUtc { get; set; }
        public DateTime? ExpirationTimeUtc { get; set; }

        public string[] Errors { get; set; } = new string[0];
    }
}
