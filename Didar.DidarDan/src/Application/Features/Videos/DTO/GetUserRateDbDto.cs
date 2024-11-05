namespace Application.Features.Videos.DTO;

public class GetUserRateDbDto
{
    public GetUserRateDbDto(long rank)
    {
        Rank = rank;
    }
    public long Rank
    {
        get;
        set;
    }
}