namespace Application.Features.Videos.DTO;

public record VideoResponseDbDto(int Id, string URL, int Rate, string Thumbnail, bool IsPinned, Guid? accUserBizDomainId, Guid? UserId, string? Title, string? Description);