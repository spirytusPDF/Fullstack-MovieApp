namespace MoviesWeb.Server.Contracts.User
{
    public class UserUpdateContract
    {
        public string Password { get; set; }
        public string? NewGenre {  get; set; }
        public string? NewLogin { get; set; }
        public string? NewCity {  get; set; }
    }
}
