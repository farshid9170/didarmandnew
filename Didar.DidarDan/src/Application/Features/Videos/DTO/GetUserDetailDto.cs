namespace Melad.CleanArchitecture.Application.Features.Videos.DTO;

public record GetUserDetailDto(string FullName,int UserRate,string PictureFileName,long UserRankInTenant,long UserRankInGlobal);