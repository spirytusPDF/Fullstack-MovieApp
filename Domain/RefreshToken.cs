using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class RefreshToken
    {
        public Guid Id { get; set; }
        public string TokenHash {  get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
        public DateTime? RevokeAtUtc { get; set; }
        public string SecurityStamp { get; set; } = string.Empty;
        public Guid UserId { get; set; } = Guid.Empty;
        public User? User { get; set; } = null;
    }
}
