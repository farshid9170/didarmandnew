namespace Domain.DidarDan.Dtos
{
    public class VideoDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public bool IsVisable { get; set; }
        public string? Description { get; set; }
    }
}
