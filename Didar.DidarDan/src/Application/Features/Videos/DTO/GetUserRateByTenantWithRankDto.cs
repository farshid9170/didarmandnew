namespace Application.Features.Videos.DTO;

public record GetUserRateByTenantWithRankDto(string FullName, int UserRate, string PictureFileName, long Rank,Guid UserId, Guid BizDomainId);