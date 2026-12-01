namespace MoviesWeb.Server.Contracts
{
    public class UpdatePasswordContract
    {
        public string OldPassword {  get; set; }
        public string NewPassword { get; set; }
    }
}
