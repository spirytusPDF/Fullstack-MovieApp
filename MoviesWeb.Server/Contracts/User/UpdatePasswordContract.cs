namespace MoviesWeb.Server.Contracts.User
{
    public class UpdatePasswordContract
    {
        public string OldPassword {  get; set; }
        public string NewPassword { get; set; }
    }
}
