namespace Domain.DidarDan.Dtos
{
    public class AddVideoAsWatchedVideoCommand
    {
        public Guid VideoId { get; set; }
        public Guid AccUserBizDomainId { get; set; }
    }
}
