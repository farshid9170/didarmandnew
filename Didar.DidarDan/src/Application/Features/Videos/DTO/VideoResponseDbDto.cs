namespace Melad.CleanArchitecture.Application.Features.Videos.DTO;

public record VideoResponseDbDto(int Id,string URL,int Rate,string Thumbnail,Guid? accUserBizDomainId);