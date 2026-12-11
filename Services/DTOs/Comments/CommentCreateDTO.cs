namespace Services.DTOs.Comments
{
    public class CommentCreateDTO
    {
        public string Title { get; set; }
        public string Text { get; set; }
        public Guid UserId { get; set; }
        public int MovieId { get; set; }
    }
}
