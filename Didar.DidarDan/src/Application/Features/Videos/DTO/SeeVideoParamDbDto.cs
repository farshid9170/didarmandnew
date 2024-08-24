namespace Application.Features.Videos.DTO;

public record SeeVideoParamDbDto(int VideoId, Guid accUserBizDomainId, DateTime CreateDateTime);