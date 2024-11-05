namespace Application.Features.Videos.DTO;

public record GetUserRateByTenantWithRankDto(string FullName, double UserRate, string PictureFileName, long Rank);