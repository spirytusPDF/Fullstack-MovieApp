using System.Globalization;

namespace MoviesWeb.Server.Contracts.User
{
    public class LoginResponse
    {
        public string AccessToken { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
    }
}
