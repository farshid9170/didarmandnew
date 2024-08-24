namespace Domain.DidarDan.Dtos
{
    public class UserDto
    {
        public Guid UserId { get; set; }
        public Guid UserBizDomainId { get; set; }
        public long UserRate { get; set; }
    }
}
