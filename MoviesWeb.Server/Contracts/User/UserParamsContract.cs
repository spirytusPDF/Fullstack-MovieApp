namespace MoviesWeb.Server.Contracts.User
{
    public class UserParamsContract
    {
        public string? Login { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
        public string? Sort { get; set; }
        public int? Page { get; set; }
        public int? PageSize { get; set; }
    }
}
