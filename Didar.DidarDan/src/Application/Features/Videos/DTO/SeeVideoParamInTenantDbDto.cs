namespace Application.Features.Videos.DTO;

public record SeeVideoParamInTenantDbDto(int VideoId, IEnumerable<Guid> accUserBizDomainIds);