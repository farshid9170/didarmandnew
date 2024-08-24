namespace Application.Features.Videos.DTO;

public record GetAllVideoWithShowDto(int Id, string URL, int Rate, string Thumbnail, bool IsSee, string Title, string Description, bool IsPinned);