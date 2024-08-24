namespace Domain.DidarDan
{
    public class AccUserBizDomainVideo
    {
        public Guid VideoId { get; set; }
        public Guid AccUserBizDomainId { get; set; }
        public double RecentScore { get; set; }
        public DateTime CreateDateTime { get; set; }
    }
}
