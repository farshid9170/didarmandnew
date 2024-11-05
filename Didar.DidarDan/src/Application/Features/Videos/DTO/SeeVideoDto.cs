namespace Application.Features.Videos.DTO;

public record SeeVideoDto(int VideoId, Guid TenantId, Guid UserId);