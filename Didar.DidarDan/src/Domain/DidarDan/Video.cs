namespace Domain.DidarDan
{
    public class Video
    {
        public Guid Id { get; set; }
        public Guid StepId { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public string? Description { get; set; }
        public string Thumbnail { get; set; }
        public bool IsVisable { get; set; }
        public int OrderNumber { get; set; }
    }
}
