namespace Application.Features.Videos.DTO;

public record GetUserDetailDto(string FullName, double UserRate, string PictureFileName, long UserRankInTenant, long UserRankInGlobal);