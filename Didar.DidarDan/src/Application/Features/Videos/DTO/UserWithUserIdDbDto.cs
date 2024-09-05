namespace Application.Features.Videos.DTO;

public class UserWithUserIdDbDto
{
    public UserWithUserIdDbDto(string FullName, double UserRate, string PictureFileName, Guid UserId, Guid BizDomainId)
    {
        this.FullName = FullName;
        this.UserRate = UserRate;
        this.PictureFileName = PictureFileName;
        this.UserId = UserId;
        this.BizDomainId = BizDomainId;
    }

    public string FullName { get; set; }
    public double UserRate { get; set; }
    public string PictureFileName { get; set; }
    public Guid UserId { get; set; }
    public Guid BizDomainId { get; set; }
};