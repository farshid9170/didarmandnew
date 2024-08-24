namespace Application.Features.Videos.DTO;

public record GetUserRateByTenantDto(string FullName, int UserRate, string PictureFileName,Guid UserId,Guid BizDomainId);